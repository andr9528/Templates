# Templates

- Contains subfolder, which content should be copyable, and ready to use.
- Folders full solutions will contain some default implementation files, which can be kept or deleted.
- Folders might also include some example implementation, to help get started.
- Renaming of some folder / projects / solution files will be needed.
  - Remember to change paths inside projects / solution / GitHub Action files.

## Template Folders

Below are listed information which should be the same for each template, followed by details about each template.

- Targets .Net 10

### Entity Framework Core Template

Designed to be easily mergeable and used together with either of the Uno Platform templates.

- Only has Library projects, so can be combined with other templates.
- Included Projects
  - Abstraction
  - Model
  - Persistence using Entity Framework Core
  - Startup.
- Startup Includes
  - Modular Startup Abstract class
  - Modules
    - Database Context Module
    - Query Service Registration Module
    - Logging Module

### Uno Platform Browser Template

WIP

- Also targets .Net 10 BrowserWASM.
- Includes Web Api project

### Uno Platform Desktop Template

WIP

- Also targets .Net 10 Desktop.
- Includes Web Api project
