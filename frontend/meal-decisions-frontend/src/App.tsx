import { useEffect, useState } from "react";
import "./App.css";
import recipeService from "./services/recipe";
import { type readRecipeDto } from "./types/Recipe";
import RecipeCard from "./components/RecipeCard";

function App() {
  const [recipes, setRecipes] = useState<readRecipeDto[]>([]);
  useEffect(() => {
    const load = async () => {
      const data = await recipeService.getAll();
      console.log("data fetched", data);
      console.log("type: ", typeof data);
      setRecipes(data);
    };
    load();
  }, []);
  useEffect(() => {
    console.log("recipes is ", recipes);
  }, [recipes]);

  const recipeList = recipes.map((recipe) => {
    return (
      <li key={recipe.id}>
        <RecipeCard recipe={recipe} />
      </li>
    );
  });

  console.log("recipes list li tags ", recipeList);

  return (
    <>
      <h1>Hello World</h1>
      <ul>{recipeList}</ul>
    </>
  );
}

export default App;
