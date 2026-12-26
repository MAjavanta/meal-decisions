import { type readRecipeDto } from "../types/Recipe";

export default function RecipeCard({ recipe }: { recipe: readRecipeDto }) {
  console.log("recipe card created, name is ", recipe.name);
  return (
    <article>
      <h2>{recipe.name}</h2>
    </article>
  );
}
