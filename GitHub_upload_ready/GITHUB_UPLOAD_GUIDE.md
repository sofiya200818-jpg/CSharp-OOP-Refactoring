# Публікація проєкту на GitHub

1. Створіть на GitHub новий **Public** repository (наприклад, `oop-console-application`). Не додавайте README автоматично, якщо він уже є в цьому проєкті.
2. Відкрийте термінал у папці `CSharp_OOP_Refactoring`.
3. Виконайте команди, замінивши URL на адресу власного репозиторію:

```powershell
git init
git add .
git commit -m "Complete console interface and design document"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/oop-console-application.git
git push -u origin main
```

4. Переконайтеся, що репозиторій відкривається в режимі інкогніто. Надішліть викладачу URL репозиторію та файл `DESIGN_DOCUMENT.md` (він також лежить у корені репозиторію).

Не додавайте `bin`, `obj`, `.vs` та інші збірочні каталоги. Вони виключені через `.gitignore`.
