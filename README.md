# Тенге в рублях для Steam

Плагин показывает примерную стоимость игр в рублях рядом с ценой в тенге в магазине Steam для Windows. При скидке пересчитывает итоговую цену. Регион, баланс и валюта оплаты остаются прежними.

**[Скачать установщик для Windows x64](https://github.com/vladsodev/steam-kzt-rub/releases/latest/download/Steam-KZT-RUB-Setup.exe)** · [Все файлы релиза](https://github.com/vladsodev/steam-kzt-rub/releases/latest)

| Пример | Цена в магазине | С плагином |
| --- | ---: | ---: |
| Cyberpunk 2077 | 5 399 ₸ | 5 399 ₸ ≈ 971 ₽ |
| Elden Ring | 11 699 ₸ | 11 699 ₸ ≈ 2 103 ₽ |

Примеры рассчитаны по курсу 17,9778 ₽ за 100 ₸. Сумма списания зависит от способа оплаты.

## Установка

1. Сохраните прогресс и закройте игры.
2. Запустите **Steam-KZT-RUB-Setup.exe**, проверьте путь к Steam и нажмите **ОК**.
3. После запуска Steam откройте **Магазин → Скидки**. Рядом с ценами в ₸ появятся голубые суммы в ₽.

Установщик закрывает Steam, устанавливает [Millennium 3.7.0](https://github.com/SteamClientHomebrew/Millennium/releases/tag/v3.7.0), включает плагин и запускает Steam. Если Millennium уже установлен, его версия сохраняется. Проверено на Windows x64 с Millennium 3.7.0.

**Установщик не подписан.** Windows может показать предупреждение. Сверить SHA-256 с контрольной суммой в релизе можно в PowerShell.

```powershell
Get-FileHash .\Steam-KZT-RUB-Setup.exe -Algorithm SHA256
```

## Ручная установка и отключение

Если Millennium уже установлен, скачайте файл [local.steam.kzt-rub.star](https://github.com/vladsodev/steam-kzt-rub/releases/latest/download/local.steam.kzt-rub.star). Положите файл в папку `millennium\plugins` внутри папки Steam. Перезапустите клиент, откройте **Steam → Millennium → Плагины**, включите **Тенге в рублях**, сохраните изменения и подтвердите перезагрузку.

Чтобы отключить пересчёт, выключите плагин в том же меню и сохраните изменения. Для удаления плагина после отключения закройте Steam и удалите `local.steam.kzt-rub.star` из папки плагинов. Сам Millennium при этом останется установленным.

## Откуда берётся курс

Плагин запрашивает [ежедневный курс Банка России](https://www.cbr.ru/scripts/XML_daily.asp), учитывает номинал KZT и округляет результат до целого рубля. Курс хранится в памяти шесть часов. Запрос не содержит цен игр или идентификаторов аккаунта.

Если рубли не появились, проверьте, что магазин показывает цены в тенге и плагин включён. Для первой загрузки курса нужен интернет. Если ЦБ недоступен, повторите попытку через пять минут, обновив страницу магазина.

## Сборка из исходников

Понадобятся Windows x64, Node.js 26 с npm, PowerShell и компилятор C# из .NET Framework 4.x. В корне проекта выполните команды по порядку.

```powershell
npm.cmd ci
npm.cmd test
New-Item -ItemType Directory -Force dist
npm.cmd run build
.\installer\build.ps1
```

Скрипт загружает архив Millennium с GitHub, сверяет SHA-256, запускает тесты установки во временных каталогах проекта и создаёт EXE в `dist`. Сам Steam при сборке не изменяется.

- [Обработка цен в магазине](webview/store.js)
- [Получение курса](backend/main.lua)
- [Настройки плагина](frontend/index.tsx)
- [Установщик](installer/Setup.cs) и [его тесты](installer/Tests.cs)

Независимый проект, не связан с Valve. Millennium распространяется по [лицензии MIT](installer/Millennium-LICENSE.txt).
