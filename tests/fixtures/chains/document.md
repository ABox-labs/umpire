# ChainsArchitecture

## Concepts

- `Model/`: a Model, required
- `Store/`: a Store
- `Job/`: a Job
- `Report/`: a Report
- `View/`: a View
- `Module/*/`: each folder is a Module
  - `Panel/`: a Panel
- `Screen/*/`: each folder is a Screen
  - `Panel/`: a Panel

## View

- A View type must have a name that ends with 'View' or a name that ends with 'Page'.
- A View type must be a record or sealed.
- A View type that is sealed must not use a Model type or a Store type.

## Job

- A Job type must have a name that ends with 'Task' or a name that ends with 'Work'.
- A Job type or a Report type must be a record or sealed.
- A Job type must not use a Model type or a Store type that is abstract.

## Report

- A Report type must be either a record or sealed and not abstract.
- A Report type must not use both a Model type and a Store type.

## Store

- A Store type must be a record or both sealed and abstract.

## Panel

- A Panel type must not use a Panel type in another Module or a Module type in another Module.
- A Panel type under a Module or under a Screen must not use a Store type.

## Model

- A type that is neither a Model type nor a Store type nor a Job type must not use a Report type.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
