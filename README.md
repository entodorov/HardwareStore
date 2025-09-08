Как се пуска
1. Пуснете проекта в Vusual Studio
2. Уверете се че имате .NET 7
3. Променете Connection string-а с вашия на трите места: 1. HardwareDBContext (DataLayer) 2.Program.cs (ConsoleApp2) 3.appsettings.json (MVCPresentationLayer)
4. Отидете в графата Tools , върху Nuget Package Manager и пуснете Package Manager Console
5. В конзолата която пуснахте изберете DataLayer като default project след което напишете и пуснете командата "add-migration mg1" след което изчакайте да завърши и напишете командата "update-database"
6. Изберете ConsoleApp2 като startup project и го пуснете
7. (Не е задължително)Ако искате да заредите примерните продукти отидете в TempConsoleApp променете променливата path да сочи към папката product images след което изберете TempConsoleApp като startup project и го пуснете
8. Готово, вече можете да пуснете MVCPresentationLayer. Админ акаунта е "4ChanUser" с парола "JaxEnjoyer".
9. Когато сте с админ акаунта и отидете в горното меню, то директно ше ви препрати в админския панел на категорията която изберете.
