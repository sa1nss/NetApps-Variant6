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
admin=user=operator=None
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
    call("POST",path,201,{"value":25.5})
    call("GET","/ping",200)
    call("GET",path+"?take=5",200,token=admin)
finally:
    call("DELETE",f"/api/devices/{temp}",204,token=admin)
call("DELETE",f"/api/devices/{temp}",404,token=admin)
print("ALL CHECKS PASSED")
