# Auto-fill book data when user enters only the title

This guide shows how to make your system automatically fill book fields (`author`, `isbn`, `Description`, `ThumbnailUrl`, etc.) when the user types only the book name/title.

## Goal

When the client sends only:

- `title` (or partial title)

Your backend should:

1. Search external providers through `BookAggregatorService`.
2. Pick the best result.
3. Map external data into your `Book` entity.
4. Save it with `IsImported = true`, `ExternalSource`, and `ExternalId`.

---

## 1) Improve provider DTO mapping (include `externalSource` and `externalId`)

In each provider (`GoogleBookService`, `OpenLibraryBookService`, `NytimesBookService`, `HardcoverBookService`), return values like this:

```csharp
return BookProviderHelpers.SameLang(
    title,
    authors,
    description,
    thumb,
    externalSource: "google", // or openlibrary/nytimes/hardcover
    externalId: x.Id ?? "",    // provider-specific id
    isbn: extractedIsbn
);
```

This makes deduplication and tracing source much better in `BookAggregatorService`.

---

## 2) Add a service that creates a `Book` from title

Create a use-case service, for example: `BookAutoFillService`.

```csharp
using Pass.Domain.Models.Book;
using Pass.Infrastructure.Books;

public sealed class BookAutoFillService
{
    private readonly BookAggregatorService _aggregator;
    private readonly IBookRepository _bookRepository;

    public BookAutoFillService(BookAggregatorService aggregator, IBookRepository bookRepository)
    {
        _aggregator = aggregator;
        _bookRepository = bookRepository;
    }

    public async Task<Book> CreateFromTitleAsync(string title, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required");

        var results = (await _aggregator.SearchAll(title, limit: 5)).ToList();
        if (!results.Any())
            throw new Exception("No book data found for this title");

        // Simple best-match strategy (can be upgraded with fuzzy score)
        var best = results.First();

        // Optional: prevent duplicates in your DB by title+author
        var existing = await _bookRepository.FindByTitleAuthorAsync(best.Title, best.Authors);
        if (existing != null)
            return existing;

        var entity = new Book
        {
            title = best.Title,
            author = best.Authors,
            isbn = best.Isbn ?? string.Empty,
            Description = best.Description,
            ThumbnailUrl = best.Thumbnail,
            publishedDate = DateTime.UtcNow,
            CategoryId = categoryId,
            ExternalSource = best.ExternalSource,
            ExternalId = best.ExternalId,
            IsImported = true
        };

        await _bookRepository.AddAsync(entity);
        await _bookRepository.SaveChangesAsync();

        return entity;
    }
}
```

---

## 3) Add API endpoint for the UI

Example endpoint:

```csharp
[HttpPost("auto-fill")]
public async Task<IActionResult> AutoFill([FromBody] AutoFillBookRequest request)
{
    var book = await _bookAutoFillService.CreateFromTitleAsync(request.Title, request.CategoryId);
    return Ok(book);
}

public sealed class AutoFillBookRequest
{
    public string Title { get; set; } = "";
    public int CategoryId { get; set; }
}
```

So the frontend sends only title + category, and backend fills everything else.

---

## 4) Frontend behavior (what you asked for)

When user types book name and clicks button (or on blur/debounce):

1. Call `POST /books/auto-fill` with `{ title, categoryId }`.
2. Receive filled object.
3. Populate form fields automatically.
4. Allow user to edit before final save.

---

## 5) Recommended quality improvements

- Use a better best-match ranking:
  - exact title first
  - then closest title (Levenshtein/fuzzy)
  - prefer items with ISBN and thumbnail
- Keep your dedupe key as title+author+isbn if available.
- Cache external calls for repeated titles.
- Log provider failures inside `SafeSearchAsync` (now it swallows exceptions).

---

## 6) Important notes for your current code

- `BookAggregatorService` already supports multi-provider search and dedupe, so it is the right place to start.
- Many provider mappers currently call `SameLang(...)` without source/id; populate them to preserve provenance.
- If your project has a `BookListing` flow (`ImageBook`), you can still store thumbnail in `Book.ThumbnailUrl` and copy it to listing images later.

