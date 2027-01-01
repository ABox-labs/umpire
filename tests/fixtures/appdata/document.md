# AppDataArchitecture

## Concepts

- `Features/*/`: each folder is a Feature, flat and named as folder

## Feature

- A Feature type must not use namespace 'System.Text' or namespace 'System.Net'.
- A Feature type with a name that starts with 'Cart' or with a name that starts with 'Order' must not be public.
- A Feature type with attribute ObsoleteAttribute or with attribute SerializableAttribute that is sealed must be in namespace 'AppData.Kernel'.
- A Feature type that is public must have members (min 3, max 4) or members (min 6, max 7).

## All concepts

- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
