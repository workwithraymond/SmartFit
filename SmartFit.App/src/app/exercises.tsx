import { useEffect, useState } from "react";
import {
  ActivityIndicator,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from "react-native";
import {
  getExercises,
  type Exercise,
  type ExerciseVideo,
} from "../services/api";

import ExerciseVideoPlayer from "../components/ExerciseVideoPlayer";

const muscleGroups = [
  "All",
  "Chest",
  "Back",
  "Shoulders",
  "Biceps",
  "Triceps",
  "Legs and Glutes",
  "Abs and Core",
  "Cardio",
  "Stretching and Recovery",
];

export default function ExercisesScreen() {
  const [exercises, setExercises] = useState<Exercise[]>([]);
  const [search, setSearch] = useState("");
  const [muscleGroup, setMuscleGroup] = useState("All");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [selectedVideo, setSelectedVideo] =
  useState<ExerciseVideo | null>(null);

  useEffect(() => {
    let active = true;

    setLoading(true);
    setError("");

    const timer = setTimeout(async () => {
      try {
        const data = await getExercises({
          search: search.trim(),
          muscleGroup:
            muscleGroup === "All" ? undefined : muscleGroup,
        });

        if (active) {
          setExercises(data);
        }
      } catch {
        if (active) {
          setError(
            "Unable to load exercises. Make sure the backend is running."
          );
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }, 300);

    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [search, muscleGroup]);

  return (
    <ScrollView
      style={styles.container}
      contentContainerStyle={styles.content}
    >
      <Text style={styles.title}>Exercise Library</Text>

      <Text style={styles.subtitle}>
        Discover exercises and learn proper technique.
      </Text>

      <TextInput
        style={styles.searchInput}
        placeholder="Search exercises..."
        placeholderTextColor="#94a3b8"
        value={search}
        onChangeText={setSearch}
      />

      <View style={styles.filters}>
        {muscleGroups.map((group) => (
          <Pressable
            key={group}
            onPress={() => setMuscleGroup(group)}
            style={[
              styles.filterButton,
              muscleGroup === group && styles.activeFilter,
            ]}
          >
            <Text
              style={[
                styles.filterText,
                muscleGroup === group &&
                  styles.activeFilterText,
              ]}
            >
              {group}
            </Text>
          </Pressable>
        ))}
      </View>

      {loading ? (
        <ActivityIndicator
          size="large"
          color="#2563eb"
          style={styles.loader}
        />
      ) : error ? (
        <Text style={styles.error}>{error}</Text>
      ) : (
        <>
          <Text style={styles.resultCount}>
            {exercises.length} exercises found
          </Text>

          {exercises.length === 0 && (
            <Text style={styles.subtitle}>
              No matching exercises found.
            </Text>
          )}

          {exercises.map((exercise) => (
            <View key={exercise.id} style={styles.card}>
              <Text style={styles.exerciseName}>
                {exercise.name}
              </Text>

              <Text style={styles.muscleGroup}>
                {exercise.muscleGroup}
              </Text>

              <Text style={styles.description}>
                {exercise.description}
              </Text>

              <Text style={styles.details}>
                Equipment: {exercise.equipment}
              </Text>

              <Text style={styles.details}>
                Location: {exercise.workoutLocation}
              </Text>

             {exercise.videos.map((video) => (
  <Pressable
    key={video.id}
    style={styles.videoRow}
    onPress={() => setSelectedVideo(video)}
  >
    <Text style={styles.videoTitle}>
      ▶ {video.title}
    </Text>

    <Text style={styles.videoDuration}>
      {video.durationSeconds !== null
        ? `${video.durationSeconds} sec`
        : "Video demonstration"}
    </Text>
  </Pressable>
))}
            </View>
          ))}
        </>
      )}
      {selectedVideo && (
  <ExerciseVideoPlayer
    visible={true}
    title={selectedVideo.title}
    videoId={selectedVideo.youTubeVideoId}
    startSeconds={selectedVideo.startSeconds}
    onClose={() => setSelectedVideo(null)}
  />
)}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: "#f1f5f9",
  },
  content: {
    padding: 20,
    paddingBottom: 40,
  },
  title: {
    fontSize: 30,
    fontWeight: "bold",
    color: "#0f172a",
    marginBottom: 8,
  },
  subtitle: {
    fontSize: 15,
    color: "#64748b",
    marginBottom: 20,
  },
  searchInput: {
    backgroundColor: "#ffffff",
    borderWidth: 1,
    borderColor: "#cbd5e1",
    borderRadius: 12,
    padding: 14,
    fontSize: 16,
    color: "#0f172a",
    marginBottom: 16,
  },
  filters: {
    flexDirection: "row",
    flexWrap: "wrap",
    gap: 8,
    marginBottom: 20,
  },
  filterButton: {
    backgroundColor: "#ffffff",
    borderWidth: 1,
    borderColor: "#cbd5e1",
    borderRadius: 20,
    paddingHorizontal: 14,
    paddingVertical: 9,
  },
  activeFilter: {
    backgroundColor: "#2563eb",
    borderColor: "#2563eb",
  },
  filterText: {
    color: "#334155",
    fontWeight: "600",
  },
  activeFilterText: {
    color: "#ffffff",
  },
  loader: {
    marginTop: 30,
  },
  error: {
    color: "#dc2626",
    fontSize: 15,
    marginTop: 20,
  },
  resultCount: {
    color: "#64748b",
    fontSize: 14,
    marginBottom: 14,
  },
  card: {
    backgroundColor: "#ffffff",
    borderRadius: 14,
    padding: 18,
    marginBottom: 14,
    borderWidth: 1,
    borderColor: "#e2e8f0",
  },
  exerciseName: {
    fontSize: 20,
    fontWeight: "bold",
    color: "#0f172a",
    marginBottom: 5,
  },
  muscleGroup: {
    fontSize: 14,
    fontWeight: "600",
    color: "#2563eb",
    marginBottom: 10,
  },
  description: {
    fontSize: 15,
    color: "#475569",
    marginBottom: 10,
  },
  details: {
    fontSize: 14,
    color: "#64748b",
    marginBottom: 5,
  },
  videoRow: {
    backgroundColor: "#eff6ff",
    borderRadius: 8,
    padding: 12,
    marginTop: 10,
  },
  videoTitle: {
    color: "#2563eb",
    fontWeight: "600",
    fontSize: 15,
  },
  videoDuration: {
    color: "#64748b",
    fontSize: 12,
    marginTop: 4,
  },
});