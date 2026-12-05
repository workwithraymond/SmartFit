const API_BASE_URL = "http://localhost:5109/api";

export interface ExerciseVideo {
  id: number;
  title: string;
  youTubeVideoId: string;
  durationSeconds: number | null;
  startSeconds: number;
}

export interface Exercise {
  id: number;
  name: string;
  muscleGroup: string;
  equipment: string;
  workoutLocation: string;
  description: string;
  videos: ExerciseVideo[];
}

export interface ExerciseFilters {
  search?: string;
  muscleGroup?: string;
  workoutLocation?: string;
}

export async function getExercises(
  filters: ExerciseFilters = {}
): Promise<Exercise[]> {
  const params = new URLSearchParams();

  if (filters.search) {
    params.append("search", filters.search);
  }

  if (filters.muscleGroup) {
    params.append("muscleGroup", filters.muscleGroup);
  }

  if (filters.workoutLocation) {
    params.append("workoutLocation", filters.workoutLocation);
  }

  const queryString = params.toString();

  const url = `${API_BASE_URL}/exercises${
    queryString ? `?${queryString}` : ""
  }`;

  const response = await fetch(url);

  if (!response.ok) {
    throw new Error(
      `Failed to retrieve exercises: ${response.status}`
    );
  }

  return response.json();
}

export async function getExerciseById(
  id: number
): Promise<Exercise> {
  const response = await fetch(
    `${API_BASE_URL}/exercises/${id}`
  );

  if (!response.ok) {
    throw new Error(
      `Failed to retrieve exercise: ${response.status}`
    );
  }

  return response.json();
}