# LevelsArchitecture

## Concepts

- `Model/`: a Model
- `Reader/`: a Reader
- `Contract/`: a Contract
- `Handler/`: a Handler
- `Worker/`: a Worker
- `Free/`: a Free

## Reader

- A Reader type must use a Model type.

## Contract

- A Contract type must use a Model type.
- A Contract type must use one Model type and can use a Free type.
- A Contract type must inherit a Model type.

## Handler

- A Handler type can inherit a Model type.

## Worker

- A Worker type must inherit one Model type that is not abstract.
- A Worker type can use a Model type.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
