# AppDataArchitecture

## Concepts

- `Features/*/`: each folder is a Feature, flat and named as folder

## Feature

- A Feature type must not use namespace 'System.Text' or namespace 'System.Net'.
- A Feature type with a name that starts with 'Cart' or with a name that starts with 'Order' must not be public.
- A Feature type marked with [Obsolete] or marked with [Serializable] that is sealed must be in namespace 'AppData.Kernel'.
- A Feature type with a name that starts with 'Cart' must meet none of these: must not use namespace 'System.Net'; must not use namespace 'System.Text'.
- A Feature type that is public must have 3 to 4 members or have 6 to 7 members.

## All concepts

- "Can use" does not permit a type to expose the other type.
- "Can expose" also permits a use.
- A concept also has the rules of the concept that it is in, and of each concept after "which is also", if its line does not say something else.
- A type can use all types that no rule limits.
