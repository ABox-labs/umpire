# MessagesArchitecture

## Concepts

- `Domain/`: a Domain
  - `Shared/`: a Shared; the rules of a Domain do not apply to it
  - a Job type, which is also a Layer
- `Infra/`: an Infra
  - a Job type, which is also a Layer
  - a NightJob type, which is also a Job and a Layer; its rules replace the rules of a Job and a Layer on the same topic

## Shared

- A Shared place must not have an IMessage type or an IMessage type.

## Domain

- A Domain type must be a record.

## IMessage

- An IMessage type that is not abstract must be sealed and immutable.

## IRequest

- An IRequest type must not be sealed.

## IAudited

- An IAudited type under a Shared must be abstract.

## Infra

- An Infra type must not use an IMessage type except an IRequest type.

## Job

- A Job type must be sealed.
- A Job type under a Domain must be immutable.

## Layer

- A Layer type must be abstract.

## NightJob

- A NightJob type must not be sealed.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
