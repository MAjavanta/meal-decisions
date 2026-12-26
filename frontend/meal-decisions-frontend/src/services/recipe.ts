import type { readRecipeDto } from "../types/Recipe";

const baseAddress = "http://localhost:5175/api";

const getAll = async (): Promise<readRecipeDto[]> => {
  const response = await fetch(`${baseAddress}/recipe/`);
  const data: readRecipeDto[] = await response.json();
  return data;
};

export default { getAll };
