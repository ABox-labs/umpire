# NestingArchitecture

## Concepts

- `Domain/`: a Domain
  - `Shared/`: a Shared
  - `Drafts/`: a Drafts; its rules replace the rules of a Domain on the same topic
  - `Plugin/`: a Plugin; the rules of a Domain do not apply to it
  - `Closed/`: a Closed; its rules do not apply to the concepts in it
    - `Inner/`: an Inner
- `Storage/`: a Storage

## Domain

- A Domain type or a Storage type must be sealed and a record.
- A Domain type must not use a Storage type.
- A Domain type that is directly in the concept or in a nested one must have a name that ends with 'e'.
- A Domain place, for types that are directly in the concept or in a nested one, must have an ICloneable type.

## Shared

- A Shared type must not be sealed.
- A Shared type or a Plugin type must not use a Domain type.

## Drafts

- A Drafts type must not be sealed.
- A Drafts type must be not a record or abstract.
- A Drafts type can expose a Storage type.
- A Drafts type must have a name that ends with 'Order'.

## Storage

- A Storage type must not use a Domain type that is directly in the concept.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
