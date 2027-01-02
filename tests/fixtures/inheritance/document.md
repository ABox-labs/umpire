# InheritanceArchitecture

## Concepts

- `Domain/`: a Domain, which is also a Layer
  - `Shared/`: a Shared, which is also a Layer; its rules replace the rules of a Domain on the same topic
- `Infra/`: an Infra, which is also a Layer; its rules replace the rules of a Layer on the same topic
- `Host/`: a Host, which is also a Layer; the rules of a Layer do not apply to it
- `Storage/`: a Storage

## Layer

- A Layer place must have an IManifest type.
- A Layer type must be sealed and a record.
- A Layer type must not use a Layer type in another Layer.
- A Layer type except an Infra type must not use a Storage type.

## Infra

- An Infra type must not be sealed.

## IMessage

- An IMessage type must be abstract.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
