# ExactArchitecture

## Concepts

- `Domain/`: a Domain, which is also a Layer
  - `Shared/`: a Shared
  - a Query type
- `Contracts/`: a Contracts

## Layer

- A Layer type can use and expose a Layer type.

## Domain

- A Domain type can use and expose an IMessage type that is directly in the concept.

## Query

- A Query type that is directly in the concept must be sealed.

## All concepts

- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type must not use a type of another concept, if no rule permits it.
- A type can also use, but not expose, the types that its permitted types expose.
