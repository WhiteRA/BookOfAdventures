# Как помочь Book Of Adventures

[English](#english) · [Примеры коммитов](#как-оформить-коммит) · [Концепция и оглавление документации](docs/concept.md)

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

## Как оформить коммит

За основу берём [Conventional Commits](https://www.conventionalcommits.org/ru/v1.0.0/). Заголовок пишем в формате `тип: описание`. Тип указываем по-английски строчными буквами, после двоеточия ставим пробел. Короткое описание на русском начинаем с глагола, который отвечает на вопрос «что сделать?».

```text
feat: добавить характеристики героя
```

| Тип | Когда использовать | Пример заголовка |
|---|---|---|
| `feat` | Добавили новую возможность | `feat: реализовать бросок кубиков` |
| `fix` | Исправили ошибку | `fix: исправить расчёт урона при ничьей` |
| `docs` | Обновили документацию | `docs: описать правила проверки удачи` |
| `refactor` | Изменили структуру кода, сохранив его поведение | `refactor: вынести проверку удачи в отдельный метод` |
| `perf` | Улучшили производительность | `perf: ускорить загрузку иллюстраций` |
| `test` | Добавили или изменили автоматические тесты | `test: проверить, что при ничьей герой не получает урон` |
| `style` | Изменили форматирование кода | `style: выровнять отступы в Program.cs` |
| `chore` | Выполнили вспомогательную работу | `chore: изменить тестовый вывод в консоль` |

В GitKraken введи весь заголовок в **Summary**. Поле **Description** можно оставить пустым или пояснить в нём причину изменения.

Перед коммитом сверь заголовок со списком **Staged Files**. Например, если меняешь пробный вывод в `Program.cs` и дополняешь эту инструкцию, удобно сделать два коммита. Для кода подойдёт `chore: изменить тестовый вывод в консоль`, а для инструкции — `docs: добавить примеры сообщений коммитов`.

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

We follow [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/). Write the subject as `type: description` with a lowercase English type and a short Russian description starting with a verb. See the [commit examples](#как-оформить-коммит).

Use fictional examples. Keep source books, scans, personal data and secrets out of posts, screenshots and commits. Check the [ignored paths](.gitignore) and review `git diff --cached` before committing. The [MIT License](LICENSE) covers code only. Books, adventure text, illustrations, cover art and the logo are excluded.
