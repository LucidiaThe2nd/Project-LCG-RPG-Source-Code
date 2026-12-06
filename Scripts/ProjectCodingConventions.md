# Project Coding Convention
> **Note for AI Coding Agents:** Strictly follow the coding conventions written in this markdown document. DO NOT Modify the `.slnx` and `.csproj` files as Unity should ONLY be the one to recompile, regenerate the files. 

When writing code in this Unity Project, programmers are mandated to follow the conventions of the project.

## Variable Naming

### Private
**Variables**: Private variables have no declaration. Naming convention uses camelCase. Unity serializable variables have a `[SerializeField]` attribute in it except if the variable is chosen to be not Serialized. If the variable is a Non-MonoBehaviour (Not Serializable) class, interface, or not serialized, explicitly declare as private.

**Methods**: Private methods have no declaration. By C# Standards, method names use PascalCase but Unity related methods like `Awake()`, `Start()`, `Update()`, and others explicitly declare private as a way to distinguish Unity methods from other methods.

Private Unity-serialized variable:
```csharp
[SerializeField] PlayerAttackCardPool playerAttackCardPool;
```

Do not declare the access modifier for a private Unity-serialized variable:
```csharp
[SerializeField] private PlayerAttackCardPool playerAttackCardPool;
```

For a non-MonoBehaviour class, interface, or non-serialized variable, explicitly declare it as private:
```csharp
private PlayerAttackCardPool playerAttackCardPool;
```

Normal private method:
```csharp
void AddCard(AttackCardData data)
```

Unity related method:
```csharp
private void OnDestroy()
```

### Protected
Protected variables use camelCase. Unity serializable variables have a `[SerializeField]` attribute in it.

Protected variable:
```csharp
[SerializeField] protected ICameraService iCaS;
```

### Public
Public is mostly used by properties. The project minimize the use of public variables for encapsulation. By C# standards, the project uses PascalCase for public properties.

Public property:
```csharp
public IReadOnlyStats Stats => enemyStats;
```

# Service Locator
Use `GameServices` for service registration and initialization only. When a script needs another service, retrieve it during initialization, store it in a field, and use that reference afterward. Do not use `GameServices` to retrieve a service when calling it during regular behavior.

Resolve the dependency during initialization and use the stored reference:
```csharp
private IDataService dataService;

private void Awake()
{
  dataService = GameServices.Get<IDataService>();
}

void HandleSceneLoaded(Scene loadedScene)
{
  SceneData sceneData = dataService.GetSceneDataByName(loadedScene.name);
}
```

Do not retrieve the service from `GameServices` at the point of use:
```csharp
void HandleSceneLoaded(Scene loadedScene)
{
  SceneData sceneData = GameServices.Get<IDataService>().GetSceneDataByName(loadedScene.name);
}
```

# Event Listeners
When a script listens to an event that uses an enum, NEVER use a guard clause in the event handler to filter enum values. The script may use other values from that enum for different purposes.

Avoid filtering the enum with an early return:
```csharp
void OnCardEvent(CardEventType eventType)
{
  if (eventType != CardEventType.Drawn)
    return;

  HandleDrawn();
}
```

Handle relevant values explicitly instead:
```csharp
void OnCardEvent(CardEventType eventType)
{
  switch (eventType)
  {
    case CardEventType.Drawn:
      HandleDrawn();
      break;
    case CardEventType.Discarded:
      HandleDiscarded();
      break;
  }
}
```

# Class Documentation
Add a documentation block immediately before every class declaration. Keep the description detailed enough to explain the class role and responsibilities, but short enough to understand at first glance. The 90-character limit applies to pre-formatted documentation examples, script comments, not to general Markdown prose.

```csharp
// Class Name: Example Mediator
// Description: Coordinates the entity's subcomponents and provides a clear entry point
//              for external systems.
// Responsibilities:
// - Registers and unregisters the entity.
// - Coordinates state changes between subcomponents.
// - Delegates common operations to specialized handlers.
// Interfaces: IExample, IOtherInterface

public class ExampleMediator : MonoBehaviour, IExample
{
}
```

Documentation fields:
- **`Class Name`**: Use the human-readable class name.
- **`Description`**: Summarize the class purpose, key subcomponents or collaborators, and the most important responsibilities in a few short lines.
- **`Interfaces`**: List the interfaces implemented directly or inherited through the class's interface contract.

# Commenting Conventions
Here are some provided guidelines for commenting.

## Priority Tag Guidelines
> **Note for AI Coding Agents:** Always include a priority tag when inserting `TODO` or `[ ]` comments based on user plans.

> **Format Example:** `// Example TODO: <Priority = Low> To-do Example here.`
or placed before the class:
```
// To-do List
// Example [ ] - <Priority = Low/Medium/High/Urgent> Task description
```

### Tag Descriptions
- **`<Priority = Low>`** — Non-urgent, nice-to-have tasks or minor polish that can be addressed during downtime without impacting current progress or tasks that can be done later.
- **`<Priority = Medium>`** — Standard, non-blocking tasks or work dependent on high-priority items; should be addressed once immediate prerequisites are complete.
- **`<Priority = High>`** — Time-sensitive tasks essential for core functionality or imminent milestones; requires attention as soon as current blocking work finishes.
- **`<Priority = Urgent>`** — Critical blockers, active breaking bugs, or immediate action items that take precedence over all other tasks.

## Sorting Fields, Properties and Methods
### Fields/Variables
- Place all fields/variables starting in the first line inside of the class.
- When fields/variables can use the `[SerializeField]` attribute, organize it by using Unity's `[Header()]` attribute based on its role and category.
- Properties, Fields/Variables, and Methods can be grouped in a `#region`/`#endregion` directive.
  - `#region`/`#endregion` directives are named based on how they are grouped. Here are some common `#region`/`#endregion` names:
    - **`Interface Implementation Events`**: When a class implements an interface, the events from the interface are grouped under this name.
    - **`Interface Implementation Properties`**: When a class implements an interface, the properties from the interface are grouped under this name.
    - **`Class Only Properties`**: These are properties that are only accessed to those who directly references a class.
    - **`Interface Implementation Methods`**: When a class implements an interface, the methods from the interface are grouped under this name.
    - **`Unity Methods`**: When a class is a `MonoBehaviour`, all Unity Lifecycle methods (`Awake()`, `OnEnable()`, `Start()`, `Update()`, `FixedUpdate()`, `LateUpdate()`, `OnDisable()`, `OnDestroy()`) goes under this group.
    - **`Event Subscriptions`**: Mandatory when the class subscribes to events. Use `SubEvents()` and `UnsubEvents()` for events that remain subscribed through the object's lifecycle.
    - **`Event/Func Setup`**: Use when the class contains both event subscriptions and function-delegate setup.
    - **`Event Callbacks`**: Mandatory when the class contains event callback methods.
    - **`Public Methods`**: These are methods that can be only accessed when other classes have direct reference to the class.
    - **`Private Methods`**: These are methods that can be only accessed to the class itself.
    - **`Func Methods`**: Private methods assigned to function delegates for subcomponents.
    - **`Utility Methods`**: Private methods that are meant to reduce code redundancy by giving a class a utility to use.
    - **`Unity Editor Methods`**: These are Unity methods that are meant to run on the Unity Editor itself. (`OnDrawGizmos()`, `OnValidate()`, etc.)
  - Each class may have a unique `#region`/`#endregion` group based on their needs.