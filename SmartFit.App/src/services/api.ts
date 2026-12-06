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

export interface WorkoutProfileRequest {
  trainingDays: number;
  fitnessGoal: string;
  experienceLevel: string;
  workoutLocation: string;
}

export interface WorkoutPlanResponse {
  workoutPlan: string;
}

export async function generateWorkoutPlan(
  profile: WorkoutProfileRequest
): Promise<WorkoutPlanResponse> {
  const response = await fetch(
    `${API_BASE_URL}/workouts/generate`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(profile),
    }
  );

  if (!response.ok) {
    throw new Error(
      `Failed to generate workout plan: ${response.status}`
    );
  }

  return response.json();
}
export interface SaveWorkoutProfileRequest
  extends WorkoutProfileRequest {
  name: string;
  age: number;
  weight: number;
  heightFeet: number;
  heightInches: number;
  activityLevel: string;
}

export interface SaveWorkoutPlanResponse
  extends WorkoutPlanResponse {
  fitnessProfileId: number;
  workoutPlanId: number;
}

export async function saveWorkoutPlan(
  profile: SaveWorkoutProfileRequest
): Promise<SaveWorkoutPlanResponse> {
  const response = await fetch(
    `${API_BASE_URL}/workouts/save`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(profile),
    }
  );

  if (!response.ok) {
    throw new Error(
      `Failed to save workout plan: ${response.status}`
    );
  }

  return response.json();
}