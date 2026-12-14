# KeyMaster (`madi3`)

EdTech-тренажёр слепой и скоростной печати кода и текстов (C# .NET 8 Minimal API + Dark UI).

Приложение поддерживает 7 треков (`C++`, `C#`, `Python`, `Rust`, `Русский`, `Қазақша`, `База и NumPad`), переключение ОС клавиатуры (`Windows` / `macOS`), форм-факторы (`100%`, `75%`, `60%`, `NumPad`) и интерфейс на русском и казахском языках.

---

## Запуск на Windows

### 1. Что понадобится
- **.NET 8 SDK** — скачать и установить с официального сайта: https://dotnet.microsoft.com/download/dotnet/8.0
- **Git** (если будете клонировать репозиторий) — https://git-scm.com/download/win

Проверить, что .NET 8 установился, можно в **PowerShell** или **CMD** (`Win + R` → `cmd`):

```powershell
dotnet --version
```

Должна вывестись версия `8.0.xxx`.

### 2. Скачать проект

Если репозиторий ещё не скачан на компьютер:

```powershell
git clone https://github.com/mukhashzip666/madi3.git
cd madi3
```

*(Либо нажмите на GitHub зелёную кнопку **Code → Download ZIP**, распакуйте архив и откройте PowerShell / CMD внутри распакованной папки.)*

### 3. Сборка и запуск

В папке проекта выполните:

```powershell
dotnet run --launch-profile http
```

Или просто:

```powershell
dotnet run
```

После сообщения в консоли:

```text
Now listening on: http://localhost:5016
Application started. Press Ctrl+C to shut down.
```

откройте в браузере адрес:

- **http://localhost:5016** (профиль `http`)
- или **https://localhost:7246** / **http://localhost:5016** (при обычном `dotnet run`, если на Windows настроен dev-сертификат HTTPS)

> Если при запуске `dotnet run` браузер ругается на SSL-сертификат, используйте команду `dotnet run --launch-profile http` или выполните один раз `dotnet dev-certs https --trust`.

### 4. Запуск через Visual Studio (по желанию)
1. Откройте файл `KeyMaster.csproj` в **Visual Studio 2022** (с установленной рабочей нагрузкой *ASP.NET и веб-разработка*).
2. Нажмите зелёную кнопку запуска (**F5** или **Ctrl + F5**) — сайт откроется в браузере автоматически.

### 5. Остановка сервера
В окне терминала нажмите **Ctrl + C**.
