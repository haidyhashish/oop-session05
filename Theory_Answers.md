# Part 01: Theoretical Questions

## Q1 Object Copying

**a)** The reference is copied, so both variables point to the same object. A change made through one is visible through the other.

**b)** No. No new object is created, only a second reference to the existing one.

**c)** Copying a reference gives another way to reach the same object. Copying an object creates a new object with the same data.

## Q2 Shallow Copy vs Deep Copy

**a)** A new object whose fields are copied as they are. `MemberwiseClone()` does this.

**b)** A new object in which the referenced mutable objects are copied too.

**c)** Only their references are copied, so the original and the copy share the same member objects.

**d)** New member objects are created, so changing them in the copy does not affect the original. Immutable ones, such as `string`, can safely be shared.

**e)** Copying a shipment to make a new one with a different destination. A shallow copy would also change the original address.

## Q3 Static Members

**a)** A static field belongs to the class and has one value shared by all objects. An instance field has a separate value in each object.

**b)** A static method belongs to the class and is called through its name. It cannot access instance members directly, but it can through an object reference.

**c)** A constructor that initializes static data. It runs automatically, at most once, before the first object is created or a static member is used.

**d)** A class that can contain only static members. No object can be created from it, and it cannot be inherited.

## Q4 Extension Methods

**a)** A static method that can be called as if it were an instance method of an existing type, without changing that type.

**b)** `this`

**c)** In a static, non-generic, top-level class.

**d)** No. It can use only the members that are accessible to any outside code in the same position.

## Q5 Partial Classes and Methods

**a)** A class whose definition is split into several parts marked `partial`, combined by the compiler into one class.

**b)** To organize large classes, let developers work on separate files, and keep generated code apart from handwritten code.

**c)** A method declared in one part of a partial class and optionally implemented in another.

**d)** For a classic `partial void` method, the compiler removes the declaration and all calls to it. Partial methods with an explicit access modifier must be implemented.
