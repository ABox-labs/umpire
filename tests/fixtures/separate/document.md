# SeparateArchitecture

## Concepts

- `Core/`: a Core
- `Domain/`: a Domain
- `Contract/`: a Contract
- `View/`: a View
- `Report/`: a Report

## Domain

- A Domain type can expose a Core type.

## Contract

- A Contract type can expose a Domain type.

## View

- A View type can use a Contract type.

## Report

- A Report type can use a Contract type.
- A Report type must not use a Domain type.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type must not use a type of another concept, if no rule permits it.
