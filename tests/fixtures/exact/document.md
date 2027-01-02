# ExactArchitecture

## Concepts

- `Domain/`: a Domain, which is also a Layer
  - `Shared/`: a Shared
  - a Query type
- `Contracts/`: a Contracts

## Layer

- A Layer type can expose a Layer type.

## Domain

- A Domain type can expose an IMessage type that is directly in the concept.

## Query

- A Query type that is directly in the concept must be sealed.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type must not use a type of another concept, if no rule permits it.
- A type can also use, but not expose, the types that its permitted types expose.
