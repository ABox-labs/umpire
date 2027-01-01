# GenericsArchitecture

## Concepts

- `Features/*/`: each folder is a Feature
  - `Slices/*/`: each folder is a Slice
  - `Domain/`: a Domain
  - `Storage/`: a Repository

## Slice

- A Slice place must have at most one IHandler<,> type, with an ICommand<> type of the same place as a generic argument.
- A Slice place must not meet the rule 'same response'.

## Feature

- A Feature type must not use a Slice type in another Feature, except an ICommand<> type, except a generic argument of an ICommand<> type that is sealed.

## Domain

- A Domain type must not use an ICommand<> type or an IHandler<,> type.

## ICommand<>

- An ICommand<> type that is not abstract must be a generic argument of exactly one IHandler<,> type in the same Slice.
- An ICommand<> type that is not abstract must be a generic argument of at most one IValidator<> type.
- An ICommand<> type that is not abstract must have at least one IResponse type as a generic argument.

## IHandler<,>

- An IHandler<,> type that is not abstract must have exactly one ICommand<> type as a generic argument.

## IEvent

- An IEvent type must be a generic argument of at least one IEventHandler<> type or a generic argument of at least one IValidator type.
- An IEvent type must be a generic argument of at least one Domain type.

## IEntity

- An IEntity type must be a generic argument of exactly one Repository type in the same Feature and a generic argument of at most one Mapper<,> type in the same Feature.
- An IEntity type must be generic argument number 1 of exactly one Mapper<,> type.
- An IEntity type must be generic argument number 1 of exactly one Mapper<,> type.

## All concepts

- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
