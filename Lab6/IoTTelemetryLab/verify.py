import json, urllib.request, urllib.error, uuid
HOST="http://localhost:5080"
def call(method,path,expected,body=None,token=None):
    headers={"Accept":"application/json"}
    if token: headers["Authorization"]="Bearer "+token
    if body is not None: headers["Content-Type"]="application/json"
    request=urllib.request.Request(HOST+path, None if body is None else json.dumps(body).encode(),headers,method=method)
    try:
        with urllib.request.urlopen(request, timeout=10) as response:
            status,raw=response.status,response.read()
    except urllib.error.HTTPError as error:
        status,raw=error.code,error.read()
    print(f"{method} {path} -> {status} (expected {expected})")
    assert status==expected, raw.decode(errors="replace")
    try: return json.loads(raw)
    except (ValueError,TypeError): return raw.decode(errors="replace")
def login(name):
    return call("POST","/api/auth/login",200,{"userName":name,"password":name.title()+"#12345"})["token"]
admin,user,operator=[login(x) for x in ("admin","user","operator")]
call("GET","/api/devices",401)
call("POST","/api/auth/login",401,{"userName":"admin","password":"wrong"})
devices=call("GET","/api/devices",200,token=admin)
id=devices[0]["id"]
call("GET","/api/devices/999999",404,token=admin)
call("GET","/api/devices/abc",404,token=admin)
print(call("GET","/api/stats/pipes/low?below=5",200,token=admin))
print(call("GET","/api/devices/pipe-minimum?pipe=25",200,token=admin))
name="verify-"+uuid.uuid4().hex[:8]
temp=call("POST","/api/devices",201,{"name":name},admin)["id"]
try:
    call("POST","/api/devices",409,{"name":name},admin)
    call("POST","/api/devices",400,{"name":""},admin)
    call("PUT",f"/api/devices/{temp}",204,{"name":name+"-renamed"},admin)
    minimum=call("GET","/api/devices/pipe-minimum?pipe=25",200,token=admin)
    assert next(d for d in minimum if d["id"]==temp)["minimum"] is None
    path=f"/api/devices/{temp}/readings"
    call("POST",path,401,{"value":25.5,"pipe":15})
    call("POST",path,403,{"value":25.5,"pipe":15},user)
    call("POST",path,403,{"value":25.5,"pipe":40},operator)
    result=call("POST",path,201,{"value":25.5,"pipe":25},operator)
    assert result["pipe"]==25
    call("POST",path,201,{"value":25.5,"pipe":40},admin)
    call("POST",path,400,{"value":25.5,"pipe":99},admin)
    call("POST",path,400,{"pipe":15},admin)
    call("POST",path,400,{"value":1000,"pipe":15},admin)
    call("POST",path,400,{"value":20,"pipe":15,"timestamp":"2099-01-01T00:00:00Z"},admin)
    call("GET",path+"?take=0",400,token=admin)
    call("GET",path+"?take=5",200,token=admin)
finally:
    call("DELETE",f"/api/devices/{temp}",204,token=admin)
call("DELETE",f"/api/devices/{temp}",404,token=admin)
call("POST","/api/devices",403,{"name":"forbidden-device"},user)
registration={"userName":"verify_"+uuid.uuid4().hex,"password":"Verify#12345","confirmPassword":"Verify#12345"}
invalid_registration={**registration,"confirmPassword":"Mismatch#12345"}
problem=call("POST","/api/auth/register",400,invalid_registration)
assert problem["status"]==400 and problem["errors"]
created_user=call("POST","/api/auth/register",201,registration)
assert created_user["role"]=="User" and created_user["userName"]==registration["userName"]
call("POST","/api/auth/register",409,registration)
registered_token=call("POST","/api/auth/login",200,{"userName":registration["userName"],"password":registration["password"]})["token"]
call("GET","/api/devices",200,token=registered_token)
call("POST","/api/devices",403,{"name":"forbidden-device"},registered_token)
call("GET","/api/diagnostics/error",403,token=user)
problem=call("GET","/api/diagnostics/error",500,token=admin)
assert problem["status"]==500 and problem.get("traceId")
print("ALL CHECKS PASSED")
