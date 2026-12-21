# super-zapret

Приложение для Windows x64 на базе [zapret](https://github.com/bol-van/zapret). Подбирает сетевые правила для Spotify, Telegram, Discord, YouTube и Roblox.

![Окно приложения](preview.png)

## Сборка

1. Установи .NET Framework 4.8 и запусти `build.cmd`.
2. Помести рядом с EXE папку `bin` с winws, WinDivert и файлами профилей. Имена и SHA-256 указаны в [hashes.cs](hashes.cs). Бинарные файлы в репозиторий не входят.
3. Открой `super-zapret.exe`, выбери режим и нажми «Включить».

В режиме «Авто» приложение проверяет по два HTTPS-адреса раз в минуту. При повторном сбое пробует другой профиль. Ответы сайтов не гарантируют работу музыки, звонков и игр.

Профили основаны на zapret-roblox 1.9.2. [Сети Telegram](https://core.telegram.org/resources/cidr.txt) · [WinDivert](https://reqrypt.org/windivert.html)
