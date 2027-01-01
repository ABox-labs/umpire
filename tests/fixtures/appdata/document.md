# AppDataArchitecture

## Concepts

- `Features/*/`: each folder is a Feature, open to other types directly in the folder and named as folder

## Feature

- A Feature type must not use namespace 'System.Text' or namespace 'System.Net'.
- A Feature type where name starts with 'Cart' or where name starts with 'Order' must not be public.
- A Feature type with attribute ObsoleteAttribute or with attribute SerializableAttribute that is sealed must be in namespace 'AppData.Kernel'.
- A Feature type that is public must have 3 to 4 members or 6 to 7 members.

## All concepts

- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
