const baseAddress = "http://localhost:5175/api";

const getAll = async () => {
  const response = await fetch(`${baseAddress}/recipe/`);
  const data = await response.json();
  return data;
};

export default { getAll };
