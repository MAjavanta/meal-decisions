# meal-decisions

This is a plan mostly just for me listing out the steps I need to take in order to create this project.

## The Aim

I want to have a project that allows me to make decisions on what meal to eat based on constraints given to the app. This will be a simple web app with a persisted backend so it will remember the decisions that were made (and potentially use them in its algorithm).

## The Design

The app should be able to store various different meal options, and they should allow having various bits of information, such as cuisine, time taken, cost to make, whether it's breakfast, lunch, dinner, or a snack, and maybe any extra tags like "one pot", or "oven".

A recipe is a name that is associated with a set of ingredients and their amounts, as well as information like mentioned above (cuisine, cost, etc.).

## Walking Skeleton

I will approach this project by first implementing a walking skeleton. That means having the most basic bits of the end to end functionality done. The various bits can change thereafter, and components can be updated and architecture can be updated, but I want to start by implementing a functional system.

The walking skeleton needs to have a front end where a user can browse a list of recipes, pick one, and the backend should save that this recipe was picked, and at what time. The recipes and ingredients need to be saved to a database, and opening the app in the future will still remember which recipe was picked.

### Steps to achieve Walking Skeleton

- [x] create dotnet solution, gitignore, and webapi project
- [x] create simple recipe model
- [x] return list of recipes from GET request
- [x] store recipes in database and seed database
- [x] create TypeScript React project
- [x] add CORS policy
- [x] create TypeScript service to fetch recipes
- [ ] create component to show recipes
- [ ] add react router to have navigation link to see the recipes.
