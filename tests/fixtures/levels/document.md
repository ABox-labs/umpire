# LevelsArchitecture

## Concepts

- `Model/`: a Model
- `Reader/`: a Reader
- `Contract/`: a Contract
- `Handler/`: a Handler
- `Worker/`: a Worker
- `Free/`: a Free

## Reader

- A Reader type must use at least one Model type.

## Contract

- A Contract type must use at least one Model type.
- A Contract type must use exactly one Model type and can use, but not expose, a Free type.
- A Contract type must inherit from at least one Model type.

## Handler

- A Handler type can inherit from a Model type.

## Worker

- A Worker type must inherit from exactly one Model type that is not abstract.
- A Worker type can use, but not expose, a Model type.

## All concepts

- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
