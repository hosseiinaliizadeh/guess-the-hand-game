# Guess the Hand Game

<div dir="rtl" align="right">

**بازی گل یا پوچ**

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

<a name="english"></a>

## English

[فارسی](#persian) · [Screenshots & Demo](#media)

A two-player Persian Gol Ya Pooch guessing game with randomized hands and score tracking.

### Overview

A desktop adaptation of the Persian Gol Ya Pooch hand-guessing game.

### Features

- Two player names
- configurable winning score
- randomized hidden object
- alternating turns
- +1 for correct and -1 for incorrect guesses
- illustrated hand states and status messages.

### Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

### Getting started

1. Clone or download this repository and extract it if needed.
2. Open `GuessTheHandGame.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

### How to use

Enter two player names and a positive target score. Start the game, choose a closed hand and use Continue to begin the next round and check the winner.

### Notes and limitations

The original debug label displaying the hidden hand remains; the original scoring and round flow have not been changed.

### Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

### Project structure

- `GuessTheHandGame.sln` — Visual Studio solution
- `GuessTheHandGame/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

### License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.

[Back to English](#english) · [نسخه فارسی](#persian) · [Screenshots & Demo](#media)

---

<a name="persian"></a>

## فارسی

[English](#english) · [تصاویر و نمونه اجرا](#media)

<div dir="rtl" align="right">

بازی دونفره گل یا پوچ با انتخاب تصادفی دست و ثبت امتیاز.

### معرفی پروژه

نسخه دسکتاپ بازی ایرانی گل یا پوچ که در آن بازیکنان دست حاوی گل را حدس می‌زنند.

### امکانات

- ورود نام دو بازیکن
- تعیین امتیاز لازم برای پیروزی
- انتخاب تصادفی دست حاوی گل
- تعویض نوبت بازیکنان
- یک امتیاز مثبت برای حدس درست و یک امتیاز منفی برای حدس اشتباه
- تصاویر وضعیت دست‌ها و پیام‌های بازی

### پیش‌نیازها

- ویندوز ۱۰ یا ۱۱
- Visual Studio 2022 به همراه مؤلفه **.NET desktop development**
- بسته توسعه و هدف‌گیری .NET Framework 4.7.2 (Developer Pack)

### راه‌اندازی

1. مخزن را Clone کنید یا فایل ZIP آن را دانلود و استخراج کنید.
2. فایل `GuessTheHandGame.sln` را در Visual Studio باز کنید.
3. با `Ctrl+Shift+B` پروژه را Build کنید و سپس برای اجرا `F5` را بزنید.

### نحوه استفاده

نام دو بازیکن و امتیاز هدف مثبت را وارد کنید. بازی را شروع کنید، یکی از دست‌های بسته را انتخاب کنید و با دکمه Continue دور بعد را آغاز و وضعیت برنده را بررسی کنید.

### نکات و محدودیت‌ها

برچسب اشکال‌زدایی که دست حاوی گل را نشان می‌دهد همچنان در نسخه اصلی وجود دارد. منطق اصلی امتیازدهی و جریان دورهای بازی تغییر نکرده است.

### فناوری‌های استفاده‌شده

C#، Windows Forms، .NET Framework 4.7.2 و Visual Studio.

### ساختار پروژه

- `GuessTheHandGame.sln` — فایل Solution ویژوال استودیو
- `GuessTheHandGame/` — کدهای برنامه، فرم‌ها، تنظیمات و منابع موردنیاز
- `.gitignore` — جلوگیری از ورود فایل‌های تولیدشده هنگام Build و فایل‌های محیط توسعه به مخزن

### مجوز و منابع گرافیکی

در این بسته مجوزی تعیین نشده است. کد اصلی و منابع گرافیکی همراه آن حفظ شده‌اند. پیش از بازنشر عمومی، حقوق استفاده از تصاویر متعلق به اشخاص ثالث را بررسی کنید و برای کد متعلق به خودتان مجوز مناسب انتخاب کنید.

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

---

<a name="media"></a>

## Screenshots & Demo / تصاویر و نمونه اجرا

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

> Screenshots and demo will be added here. / تصاویر و نمونه اجرا به‌زودی در این بخش قرار می‌گیرند.

<!--
MAINTAINER / راهنمای صاحب پروژه:
Create docs/media/ at the repository root (next to README.md).
Upload the files listed below with the exact names. Uncomment each corresponding block when its file exists.
پوشه docs/media را کنار README.md بسازید؛ فایل‌ها را با همین نام‌ها آپلود کنید و پس از آپلود، علامت‌های کامنت هر بخش را بردارید.
Delete the visible "Screenshots and demo will be added here" notice when media is available.
پس از افزودن تصاویر، پیام «به‌زودی» را حذف کنید.
Use synthetic sample data; do not show personal information. / از اطلاعات ساختگی استفاده کنید.
-->

<!--
### Player names and target score / صفحه تنظیم نام بازیکنان و امتیاز هدف

![Player names and target score / صفحه تنظیم نام بازیکنان و امتیاز هدف](docs/media/game-setup.png)
-->

<!--
### Hand selection and score display / محیط بازی، انتخاب دست و امتیازها

![Hand selection and score display / محیط بازی، انتخاب دست و امتیازها](docs/media/gameplay.png)
-->

<!--
### One complete guessing round / یک دور کامل حدس زدن

![One complete guessing round / یک دور کامل حدس زدن](docs/media/demo.gif)
-->

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)
