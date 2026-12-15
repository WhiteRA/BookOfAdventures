# Как помочь Book Of Adventures

[English](#english) · [Концепция и оглавление документации](docs/concept.md)

Мы создаём браузерную платформу для книг-игр на C#. Уже можно запустить консольный проект, проверить правила, уточнить пример или исправить опечатку.

## Как запустить проект

Для консольного проекта нужен .NET 10 SDK. База данных пока не нужна. В Visual Studio открой [BookOfAdventures.slnx](BookOfAdventures/BookOfAdventures.slnx) и нажми **Ctrl+F5**. Для запуска из терминала перейди в корень репозитория и выполни команду ниже.

```sh
dotnet run --project BookOfAdventures/BookOfAdventures.ConsoleApp
```

## Куда обратиться

- **Есть идея или вопрос?** Начни с [Discussions](https://github.com/WhiteRA/BookOfAdventures/discussions). Расскажи, в какой ситуации игроку пригодится твоя идея.
- **Нашёл ошибку?** В [Issues](https://github.com/WhiteRA/BookOfAdventures/issues) укажи раздел и опиши, какой результат ожидался и где возникло расхождение.
- **Готов предложить правку?** Создай свою копию репозитория кнопкой **Fork**, внеси изменения в отдельной ветке и открой [Pull Request](https://github.com/WhiteRA/BookOfAdventures/pulls) в ветку `master` проекта `WhiteRA/BookOfAdventures`. Коротко напиши, что изменил и как проверил.

## Как проверить правку

Открой предпросмотр Markdown, проверь ссылки и таблицы. Если меняешь правило, сверь с ним примеры в связанных разделах.

Например, игрок дважды победил в одной книге и оба раза получил одну и ту же концовку. Остальные финалы ему пока неизвестны. По [правилам статистики](docs/accounts.md) у него две победы и одна пройденная книга. По [правилам рейтинга](docs/rating.md) первая победа даёт 13 очков, вторая — 0.

Перед публикацией проверь текст, снимки экрана и список изменённых файлов. Оставь за пределами репозитория исходные книги и сканы, данные игроков, пароли, ключи и токены. Для разбора ошибки подойдёт короткая вымышленная сцена.

Локальные материалы можно держать в каталогах `book-sources/` и `book-packages/` в корне проекта. Для личных настроек предусмотрены `.env` и `appsettings.Local.json`. [Правила Git](.gitignore) исключают эти пути из обычного добавления новых файлов. Перед коммитом проверь, что попало в него, командой `git diff --cached`.

[MIT](LICENSE) применяется только к коду. Тексты книг и приключений, иллюстрации, обложки и логотип исключены.

## English

We’re building a browser platform for gamebooks in C#. Read the [design documents in Russian](docs/concept.md) or try the console project.

Install the .NET 10 SDK. No database is required. In Visual Studio, open [BookOfAdventures.slnx](BookOfAdventures/BookOfAdventures.slnx) and press **Ctrl+F5**. You can also run the command below from the repository root.

```sh
dotnet run --project BookOfAdventures/BookOfAdventures.ConsoleApp
```

Share ideas in [Discussions](https://github.com/WhiteRA/BookOfAdventures/discussions) or report mistakes in [Issues](https://github.com/WhiteRA/BookOfAdventures/issues) with a link to the relevant section. To suggest a fix, fork the repository, edit a branch in your fork and open a pull request against `WhiteRA/BookOfAdventures` on `master`. Explain the change and check the Markdown preview, links and examples.

Use fictional examples. Keep source books, scans, personal data and secrets out of posts, screenshots and commits. Check the [ignored paths](.gitignore) and review `git diff --cached` before committing. The [MIT License](LICENSE) covers code only. Books, adventure text, illustrations, cover art and the logo are excluded.
