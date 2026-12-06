import {
  generateWorkoutPlan as generateTypeScriptPlan,
  type WorkoutProfile,
} from "../src/workouts/workoutGenerator";

import {
  generateWorkoutPlan as generateApiPlan,
} from "../src/services/api";

const trainingDays = [1, 2, 3, 4, 5, 6, 7];

const fitnessGoals = [
  "Lose Fat",
  "Build Muscle",
  "Maintain Weight",
];

const experienceLevels = [
  "Beginner",
  "Intermediate",
  "Advanced",
];

const workoutLocations = ["Gym", "Home"];

function normalizePlan(plan: string): string {
  return plan.replace(/\r\n/g, "\n").trim();
}

async function runComparisonTests() {
  let passed = 0;
  let failed = 0;
  let errors = 0;
  let total = 0;

  console.log("Starting SmartFit workout comparison tests...\n");

  for (const days of trainingDays) {
    for (const goal of fitnessGoals) {
      for (const experience of experienceLevels) {
        for (const location of workoutLocations) {
          total++;

          const profile: WorkoutProfile = {
            trainingDays: days,
            fitnessGoal: goal,
            experienceLevel: experience,
            workoutLocation: location,
          };

          const testName =
            `${days} days | ${goal} | ${experience} | ${location}`;

          try {
            const originalPlan =
              generateTypeScriptPlan(profile);

            const apiResponse =
              await generateApiPlan(profile);

            const backendPlan =
              apiResponse.workoutPlan;

            if (
              normalizePlan(originalPlan) ===
              normalizePlan(backendPlan)
            ) {
              passed++;
              console.log(`PASS: ${testName}`);
            } else {
              failed++;
              console.log(`FAIL: ${testName}`);
              console.log("TypeScript:", originalPlan);
              console.log("C#:", backendPlan);
            }
          } catch (error) {
            errors++;
            console.error(`ERROR: ${testName}`, error);
          }
        }
      }
    }
  }

  console.log("\n===== TEST SUMMARY =====");
  console.log(`Total tests: ${total}`);
  console.log(`Passed: ${passed}`);
  console.log(`Failed: ${failed}`);
  console.log(`Errors: ${errors}`);
  console.log(
    `Success rate: ${((passed / total) * 100).toFixed(2)}%`
  );
}

runComparisonTests();