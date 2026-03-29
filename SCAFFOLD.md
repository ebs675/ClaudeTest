## Project Overview:
.NET 10 Blazor web application with the primary render mode as Interactive WebAssembly. But, I would like the option to use Interactive Server in some components. The application will use Entity framework with code first migrations using a MySql database. The web app will be served up by a its main server project which will also contain the main controller based API. The project file structure is defined below. Any class libraries that require initialization or service registration in the main program.cs file should be accomplished by setting up extension methods.

## Project file folder structure and breakdown
- `eRecipe.Server`: main program project, controller based api, serves up the wasm app
- `eRecipe.Client`: The wasm application project folder
- `eRecipe.Core` : a class library containing all core app functionality.
- `eRecipe.DataAccess`: class library that will hold all the data access functionality, models, etc
- `eRecipe.Shared`: Class Library that will hold classes and dtos that will be shared between the Server, Core, and Cleint projects


## Notes:
- init a CLAUDE.md file after the entire setup is complete
- add an appropriate .gitignore file
- All pages should be stored in the Client project 
- In the Server Project, add a controller folder with an example controller. Then in the Client project, create a service to call one of the api endpoints in the example controller. Utilize said service is an example client page.