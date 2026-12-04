# Система структурованого тексту

## 1. Діаграма класів

classDiagram
    class TextElement {
        <<abstract>>
        +Render() string
    }

    class Heading {
        +string Content
        +int Level
        +Render() string
    }

    class Paragraph {
        +string Content
        +Render() string
    }

    class Hyperlink {
        +string Text
        +string Url
        +Render() string
    }

    class ImageElement {
        +string Description
        +string Url
        +Render() string
    }

    class StructuredText {
        -List~TextElement~ _elements
        +Add(TextElement element) void
        +Render() string
    }

    class TextBuilder {
        -StructuredText _document
        +AddHeading(string content, int level) TextBuilder
        +AddParagraph(string content) TextBuilder
        +AddHyperlink(string text, string url) TextBuilder
        +AddImage(string description, string url) TextBuilder
        +Build() StructuredText
    }

    TextElement <|-- Heading
    TextElement <|-- Paragraph
    TextElement <|-- Hyperlink
    TextElement <|-- ImageElement
    StructuredText o-- TextElement
    TextBuilder --> StructuredText : creates
## 2. Призначення класів

- TextElement — абстрактний базовий клас, який визначає спільний метод Render() для всіх елементів тексту.
- Heading — представляє заголовок документа та зберігає його рівень.
- Paragraph — представляє звичайний текстовий абзац.
- Hyperlink — представляє гіперпосилання з текстом і URL.
- ImageElement — представляє зображення з описом і URL.
- StructuredText — зберігає елементи документа та формує загальне текстове представлення.
- TextBuilder — надає єдиний API для створення структурованого тексту.

## 3. Використання принципів ООП

### Наслідування

Класи Heading, Paragraph, Hyperlink та ImageElement успадковують TextElement. Завдяки цьому всі елементи мають спільний базовий тип.

### Поліморфізм

Кожен клас реалізує власний варіант методу Render(). Клас StructuredText працює зі списком TextElement і викликає Render() без необхідності визначати конкретний тип елемента.

### Абстракція

Абстрактний клас TextElement визначає спільний контракт для елементів документа, приховуючи від інших частин програми особливості їхнього відображення.

### Інкапсуляція

Список елементів у StructuredText є приватним. Додавання елементів відбувається через метод Add(), що контролює доступ до внутрішнього стану документа.

## 4. Обґрунтування архітектури

Систему поділено на окремі класи, кожен з яких виконує власну відповідальність. Такий підхід спрощує підтримку та розширення програми.

Для додавання нового типу текстового елемента достатньо створити клас, успадкований від TextElement, і реалізувати метод Render(). Клас StructuredText зможе працювати з новим елементом без зміни своєї основної логіки.

Клас TextBuilder уніфікує API створення документа та дозволяє послідовно додавати різні елементи, після чого отримати готовий об'єкт StructuredText за допомогою Build().

## 5. Результат виконання

Програма створює структурований документ із заголовків, абзаців, гіперпосилання та зображення. Під час виконання кожен елемент формує власне текстове представлення, а StructuredText об'єднує результати в один документ.