import {
  Modal,
  Pressable,
  StyleSheet,
  Text,
  View,
} from "react-native";

interface ExerciseVideoPlayerProps {
  visible: boolean;
  title: string;
  videoId: string;
  startSeconds?: number;
  onClose: () => void;
}

export default function ExerciseVideoPlayer({
  visible,
  title,
  videoId,
  startSeconds = 0,
  onClose,
}: ExerciseVideoPlayerProps) {
  const videoUrl =
    `https://www.youtube.com/embed/${videoId}` +
    `?start=${startSeconds}&autoplay=1&rel=0`;

  return (
    <Modal
      visible={visible}
      transparent
      animationType="fade"
      onRequestClose={onClose}
    >
      <View style={styles.overlay}>
        <View style={styles.modalContent}>
          <View style={styles.header}>
            <Text style={styles.title}>{title}</Text>

            <Pressable onPress={onClose}>
              <Text style={styles.closeIcon}>✕</Text>
            </Pressable>
          </View>

          {visible && videoId && (
            <iframe
              src={videoUrl}
              title={title}
              width="100%"
              style={{
                aspectRatio: "16 / 9",
                border: "none",
                borderRadius: 10,
                backgroundColor: "#000000",
              }}
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
              allowFullScreen
              referrerPolicy="strict-origin-when-cross-origin"
            />
          )}

          <Pressable
            style={styles.closeButton}
            onPress={onClose}
          >
            <Text style={styles.closeButtonText}>
              Close Video
            </Text>
          </Pressable>
        </View>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  overlay: {
    flex: 1,
    backgroundColor: "rgba(0, 0, 0, 0.75)",
    justifyContent: "center",
    alignItems: "center",
    padding: 20,
  },
  modalContent: {
    width: "100%",
    maxWidth: 800,
    backgroundColor: "#ffffff",
    borderRadius: 16,
    padding: 20,
  },
  header: {
    flexDirection: "row",
    justifyContent: "space-between",
    alignItems: "center",
    marginBottom: 16,
    gap: 12,
  },
  title: {
    flex: 1,
    fontSize: 22,
    fontWeight: "bold",
    color: "#0f172a",
  },
  closeIcon: {
    fontSize: 24,
    color: "#64748b",
    padding: 5,
  },
  closeButton: {
    backgroundColor: "#2563eb",
    padding: 14,
    borderRadius: 10,
    alignItems: "center",
    marginTop: 18,
  },
  closeButtonText: {
    color: "#ffffff",
    fontSize: 16,
    fontWeight: "bold",
  },
});