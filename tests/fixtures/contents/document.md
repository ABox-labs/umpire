# ContentsArchitecture

## Concepts

- `App/`: an App, closed
  - `Features/*/`: each folder is a Feature, closed
    - `Slices/Shared/`: a SharedSlice
    - `Slices/*/`: each folder is a Slice
  - `Plugins/*/`: each folder is a Plugin

## App

- An App place can have an Installer type.

## Feature

- A Feature place must have at most one Installer type.

## Plugin

- A Plugin place must have one Installer type.
- A Plugin place must have an Installer type that is sealed.

## Slice

- A Slice place must have an IHandler type and at most one ICommand type.
- A Slice place must not have an IHandler type that is sealed.
- A Slice place, for types that are sealed, must not have an IHandler type.

## Installer

- An Installer type that is directly in the concept or sealed must be a record.

## ICommand

- An ICommand place must have an IHandler type.

## SharedSlice

- A SharedSlice type must be sealed.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
