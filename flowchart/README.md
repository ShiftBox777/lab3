# Блок-схема лабораторной работы № 3

Схема сделана в PlantUML по `Lab3/Program.cs`. Один лист соответствует одному методу. Голубые блоки показывают вызовы методов.

В `SortArrays` показана сортировка пузырьком. В исходной программе также есть шейкерная сортировка и сравнение времени. В схеме опущены по условию ДЗ.

## Листы

- [Main() — меню программы](svg/01-main.svg)
- [SortArrays() — сортировка массива](svg/02-sort-arrays.svg)
- [BubbleSort(array) — сортировка пузырьком](svg/03-bubble-sort.svg)
- [Swap(array, i, j) — обмен элементов](svg/04-swap.svg)
- [ReadArrayLength() — размер массива](svg/05-read-array-length.svg)
- [CreateArray(length) — заполнение массива](svg/06-create-array.svg)
- [CopyArray(source) — копирование массива](svg/07-copy-array.svg)
- [PrintArray(array) — вывод массива](svg/08-print-array.svg)
- [PlayGuessGame() — подготовка угадайки](svg/09-play-guess-game.svg)
- [IsInDomain(a, b) — проверка ОДЗ](svg/10-domain.svg)
- [CalculateFunction(a, b) — вычисление функции](svg/11-calculate.svg)
- [GuessAnswer(correctAnswer) — проверка ответа](svg/12-guess-answer.svg)
- [ReadInt(message) — ввод целого числа](svg/13-read-int.svg)
- [ReadDouble(message) — ввод дробного числа](svg/14-read-double.svg)
- [ConfirmExit() — подтверждение выхода](svg/15-confirm-exit.svg)
- [ShowMenu() — вывод меню](svg/16-show-menu.svg)
- [ShowAuthor() — вывод данных автора](svg/17-show-author.svg)

![Блок-схема BubbleSort](svg/03-bubble-sort.svg)

Исходник — [Lab3.puml](Lab3.puml). Для повторной отрисовки из этой папки запусти `java -jar plantuml.jar -charset UTF-8 -tsvg -o svg Lab3.puml`. Подставь путь к своему `plantuml.jar`.
