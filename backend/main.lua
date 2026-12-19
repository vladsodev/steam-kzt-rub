local millennium = require("millennium")
local datetime = require("datetime")
local http = require("http")
local cached, retry = "", 0

local function fetchRate()
    local response = http.get("https://www.cbr.ru/scripts/XML_daily.asp", {timeout = 6})
    if not response or response.status ~= 200 then return end
    local date = response.body:match('Date="([%d%.]+)"')
    for record in response.body:gmatch("<Valute%s.-</Valute>") do
        if record:find("<CharCode>KZT</CharCode>", 1, true) then
            local nominal = tonumber(record:match("<Nominal>(%d+)</Nominal>"))
            local value = record:match("<Value>([%d,%.]+)</Value>")
            local rub = value and tonumber((value:gsub(",", ".")))
            if date and nominal and nominal > 0 and rub and rub > 0 then
                return date .. "|" .. tostring(rub / nominal)
            end
        end
    end
end

---@ffi
---@return string
function getKztRate()
    local now = datetime.unix()
    if now >= retry then
        retry = now + 300
        local ok, result = pcall(fetchRate)
        if ok and result then
            cached, retry = result, now + 21600
        end
    end
    return cached
end

return {
    on_load = function() millennium.ready() end,
    on_unload = function() end,
    on_frontend_loaded = function() end
}
