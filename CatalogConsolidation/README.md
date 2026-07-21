# Design Decisions

## Assumptions

As the challenge intentionally contains ambiguities, I made the following assumptions to keep the implementation deterministic and easy to understand.

### Product identity

Since the input file does not provide a universal product identifier (SKU, GTIN, UPC, EAN, etc.), I assumed that a product is uniquely identified by the combination of:

- Name
- Brand
- Category

after normalization.

This assumption allows deterministic duplicate detection while keeping the solution simple and predictable.

The ConsolidationKey is therefore used as the technical identifier for product consolidation within the scope of this challenge.

### Seller

The provided input contains SellerName as the seller identifier, so the current implementation uses SellerName to identify the seller.

A dedicated Seller table with a stable seller identifier could improve data normalization and identity management. However, I decided to keep the existing schema because the challenge focuses on catalog consolidation rather than redesigning the seller domain model.

This also means that variations in seller names are not automatically resolved by the current implementation.

### Seller Product Identifier

The incoming JSON uses GUIDs as product identifiers.

The provided database stores SellerProductId as INTEGER.

To preserve the original seller-provided identifier, I changed SellerProductId from INTEGER to TEXT.

### Duplicate imports

Running the import process multiple times should not generate duplicate relationships between the same seller and the same product.

Therefore, I enforce uniqueness through a unique composite index on (SellerName, ProductId).

This guarantees that the same seller cannot be associated with the same product more than once.

┌───────────────────────────────┐
│           Product             │
├───────────────────────────────┤
│ Id                  INTEGER   │
│ Name                TEXT      │
│ Brand               TEXT      │
│ Category            TEXT      │
│ ConsolidationKey    TEXT      │
└───────────────┬───────────────┘
                │
                │ 1:N
                │
┌───────────────▼───────────────┐
│        SellerProduct          │
├───────────────────────────────┤
│ Id                  INTEGER   │
│ SellerName          TEXT      │
│ ProductId           INTEGER   │
│ SellerProductId     TEXT      │
└───────────────────────────────┘

## Modeling Decisions

The solution follows a layered architecture.

Application
    ↓
Repositories
    ↓
SQLite

Responsibilities are separated into:

- JsonReader
- ProductNormalizer
- CatalogService
- Repository

Each component has a single responsibility.

The ProductNormalizer is responsible for generating normalized values used to build the ConsolidationKey. The original product values received from the seller are preserved when persisting the product.

The CatalogService contains the consolidation workflow and determines whether the incoming product should be inserted as a new product or linked to an existing product.

This separation makes the solution easier to test, maintain, and explain.

## Database Changes

The existing database was extended to support catalog consolidation.

- Added ConsolidationKey to Product.
- Created a unique index on Product.ConsolidationKey.
- Changed SellerProduct.SellerProductId from INTEGER to TEXT.
- Created a unique composite index on (SellerName, ProductId).

## Data Migration and Backfill

Data Migration and Backfill

Since the existing database already contained 975 products, the newly added ConsolidationKey field required a backfill before being enforced as NOT NULL.

The backfill process:

- Read all existing products from the Product table.
- Applied the same normalization strategy used for incoming products.
- Generated a ConsolidationKey using the normalized Name, Brand, and Category.
- Validated that the generated keys did not contain duplicates.
- Persisted the generated keys for all existing products.
- After the backfill was successfully completed, ConsolidationKey was configured as a required field.

This ensures that existing catalog data follows the same consolidation rules as newly imported products.

The unique ConsolidationKey index ensures that two products with the same normalized identity cannot be inserted into the Product table.

The composite unique index prevents duplicate seller-product relationships.

## Duplicate Detection Strategy

Each incoming product generates a ConsolidationKey.

ConsolidationKey =

Normalize(Name)
+
Normalize(Brand)
+
Normalize(Category)

The normalization process:

- lowercases text
- trims leading and trailing spaces
- removes diacritics/accents
- normalizes duplicated whitespace
- normalizes equivalent quote representations into a canonical representation

Example:

" Samsung Galaxy S23 "

↓

"samsung galaxy s23"

Quote normalization example:

Tablet iPad Pro 12.9"
Tablet iPad Pro 12.9''
Tablet iPad Pro 12.9”

These equivalent quote representations are normalized to the same canonical representation before generating the ConsolidationKey.

The normalization is applied only for duplicate detection. The original product values are preserved when persisting the product to the database.

Products with the same ConsolidationKey are considered duplicates.

When a duplicate is found:

- Product is NOT inserted.
- SellerProduct relationship is created between the existing product and the incoming seller.
- If the seller is already associated with the product, the relationship is not duplicated.

This approach provides deterministic duplicate detection while preserving the original product data for traceability and display purposes.

The ConsolidationKey is a deterministic heuristic based on normalized product attributes. 
It is not considered a universal product identity. 
In a production marketplace, a canonical identifier such as GTIN/EAN, SKU, or another trusted product identifier would be preferable when available.

## Security Considerations

SQL Injection

Incoming product data is treated as untrusted input and is never concatenated directly into SQL statements. 
Database access is performed through Entity Framework Core and LINQ, which uses parameterized queries. 
Therefore, values containing SQL-like characters, such as TestBrand'; SELECT 1; --, are persisted as plain data and cannot alter the structure of the executed SQL statement.

## Trade-offs

The challenge intentionally leaves room for interpretation.

I intentionally chose a deterministic duplicate detection strategy.

Advantages

- Simple
- Easy to explain
- Predictable
- Fast

Disadvantages

Products with slightly different names may not match.

Example

Galaxy S23

Samsung Galaxy S23

In a production environment I would evaluate fuzzy matching techniques or machine learning models.

Since the challenge explicitly states that production scalability is not required, I prioritized readability and deterministic behavior.

## Future Improvements

Possible future improvements include:

- Fuzzy matching (Levenshtein Distance)
- Product similarity scoring
- Batch inserts
- Bulk queries
- Background processing
- Import progress tracking
- Parallel processing
- Structured logging
- Unit tests
- Integration tests
- Metrics and observability

## Advanced Product Matching

During the analysis of the provided catalog, several potential product duplication scenarios were identified involving different textual representations of the same or potentially equivalent product attributes.

Examples include:

"Levis" vs. "Levi's"
"Processor" vs. "Processador"
"Router" vs. "Roteador"
"Photography" vs. "Photo"
"Smart TV Samsung 55\"" vs. "Smart TV Samsung 55"
"Tablet iPad Pro 12.9\"" vs. "Tablet iPad Pro 12.9"

With the current deterministic normalization strategy, these values may generate different normalized representations and therefore different ConsolidationKey values.

The current implementation intentionally does not treat these values as equivalent. Automatically removing or ignoring punctuation, translating terms, or applying aggressive text transformations could lead to false positives and incorrectly consolidate different products.

## Language and Semantic Variations

The catalog may contain semantically equivalent product attributes written in different languages or using different terminology.

For example:

"Processor" vs. "Processador"
"Router" vs. "Roteador"
"Photography" vs. "Photo"

The current normalization strategy does not perform translation, synonym resolution, or semantic matching. 
Therefore, these values generate different ConsolidationKey values even when they may refer to the same product characteristic or concept.

Automatically translating or mapping terms between languages was intentionally left out of the current implementation because it introduces additional complexity and requires domain-specific knowledge, a controlled product taxonomy, or a canonical attribute model.

## Potential Matching Improvements

A more advanced product matching strategy could be introduced to address these scenarios.

Possible approaches include:

- A canonical brand catalog with stable BrandId values.
- A controlled product taxonomy with canonical attribute values.
- A synonym dictionary for known equivalent terms across languages.
- Fuzzy matching for detecting similar textual values.
- Product similarity scoring.
- Semantic matching or embeddings for more advanced product similarity detection.
- A hybrid approach combining deterministic identifiers, canonical attributes, and similarity matching.

For example, a controlled taxonomy could map:
"Processor" "Processador" "CPU"
to a canonical concept such as: "PROCESSOR"

Similarly: "Router" "Roteador"
could be mapped to: "ROUTER"

For the scope of this challenge, the implementation uses deterministic normalization and explicitly documents these limitations rather than introducing heuristic or semantic matching that could produce unexpected consolidations.

## Architecture

ProductEntry.json
     │
     ▼
JsonReader
     │
     ▼
ProductNormalizer
     │
     │ Generate ConsolidationKey
     ▼
CatalogService
     │
     ├── Product exists?
     │       │
     │       ├── YES → Create SellerProduct
     │       │
     │       └── NO  → Insert Product
     │                    │
     │                    ▼
     │              Insert SellerProduct
     │
     ▼
Repositories
     │
     ▼
SQLite