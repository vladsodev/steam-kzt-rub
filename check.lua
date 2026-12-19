local now, calls = 0, 0
package.loaded.millennium = {}
package.loaded.datetime = {unix=function() return now end}
package.loaded.http = {get=function()
    calls = calls + 1
    if calls == 1 then return nil end
    if calls == 2 then
        local xml = arg[1] and dofile(arg[1]) or
            '<ValCurs Date="01.01.2026"><Valute ID="a"><CharCode>KZT</CharCode><Nominal>100</Nominal><Value>17,9778</Value></Valute></ValCurs>'
        return {status=200,body=xml}
    end
end}
dofile("backend/main.lua")
assert(getKztRate() == "")
now = 301
local rate = getKztRate()
print(rate)
assert(rate ~= "")
if not arg[1] then assert(rate=="01.01.2026|0.179778") end
assert(getKztRate()==rate and calls==2)
now = 23000
assert(getKztRate()==rate and calls==3)
print("OK")
