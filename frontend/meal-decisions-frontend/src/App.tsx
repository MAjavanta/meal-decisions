import { useEffect } from "react";
import "./App.css";
import recipeService from "./services/recipe";

function App() {
  useEffect(() => {
    console.log(recipeService.getAll());
  }, []);

  return (
    <>
      <h1>Hello World</h1>
    </>
  );
}

export default App;
