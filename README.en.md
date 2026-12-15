<p align="center">
  <img src="docs/assets/book-of-adventures.svg" width="156" alt="A lighthouse rising from an open book">
</p>

# Book Of Adventures

**Gamebooks in your browser** · [Русский](README.md) · [Design notes in Russian](docs/concept.md) · [Discussions](https://github.com/WhiteRA/BookOfAdventures/discussions)

Remember the books where you chose which page to turn to next? In Book Of Adventures, you decide where to go and when to risk a roll of the dice. The game keeps your character sheet up to date and applies the rules of each book.

**We’ve started the console prototype.** You can [run the starter project](CONTRIBUTING.md#english) to check your setup. While we work on the game rules, try making a choice right here.

## The lighthouse

> The island isn’t on your chart. A lighthouse beam cuts through the fog. Three short flashes, a pause, then two more. When you were children, you and your sister used that signal to call each other home.

<details>
<summary><strong>Answer with your lantern</strong></summary>

You flash the signal back. Lights appear along the reef, one by one, marking a narrow passage. Someone on the pier is holding your old red scarf overhead.

</details>

<details>
<summary><strong>Douse the lights and sail around the island</strong></summary>

Beyond the headland you spot a second lighthouse. Its beam sweeps across the water and briefly lights up the stern of the ship that vanished with your sister seven years ago.

</details>

## How play works

- **Choices are final.** You can’t undo a decision or reroll the dice. If your character dies, you start a new run.
- **Each book sets the rules.** The left page holds your character sheet. The right page shows the current passage and only the actions available to you. On a phone, a bookmark opens the character sheet.
- **Guests can try a selection of books.** Guest runs have no saves. Sign in to access the full library and resume at the exact step you left, even in the middle of a fight.
- **Endings are yours to discover.** A new ending earns points. A repeat win still counts in your stats. The game keeps the total number of endings a secret.

## Roadmap

| Stage | Milestone |
|---|---|
| Complete | [Game design](docs/concept.md), [page layout](docs/design.md) and [book preparation](docs/books.md) |
| Up next | A C# rules engine, a short console adventure and tests for the game rules |
| Local pilot | An ASP.NET Core website with a library, character sheets and saved runs |
| Before going live | Test on a slow connection and low-end hardware, then deploy to Debian |

We’ve chosen **C# and .NET 10** for the pilot. We’ll use **PostgreSQL** for accounts, saved games and player statistics. The first console adventure will run without a database.

The server will render HTML. The browser will display each passage and animate page turns and dice rolls. Our [performance targets](docs/performance.md) are **50 KB** for the initial page excluding illustrations and **5 KB** for a typical turn. We’ll measure both on the prototype.

## Contributing

[Share an idea](https://github.com/WhiteRA/BookOfAdventures/discussions), [report a problem](https://github.com/WhiteRA/BookOfAdventures/issues) or [suggest a change](CONTRIBUTING.md#english). You can help today by checking combat examples, spotting inconsistencies in the rules or suggesting how to make a page easier to read on a small screen.

## License

The [MIT License](LICENSE) applies only to the project’s software code. Books, adventure text, illustrations, cover art and the logo are excluded. We keep source books and game archives outside the public repository.
