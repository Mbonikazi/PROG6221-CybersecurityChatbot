# PROG6221-CybersecurityChatbot
PROG6221 Cybersecurity Chatbot with Task Assistant, Quiz, and Activity Log
# Cybersecurity Chatbot - PROG6221 Part 3

## Project Overview

The Cybersecurity Chatbot is a comprehensive educational application designed to help users learn about cybersecurity while managing their security tasks. It combines an interactive conversational AI chatbot with task management, knowledge testing through quizzes, and activity tracking. This application was developed as the final POE submission for PROG6221 - Programming 2A.

The application features a voice-enabled chatbot that responds to cybersecurity-related queries, detects user sentiment, remembers conversation context, and provides helpful tips. The new features added in Part 3 include a task assistant with JSON storage, an interactive cybersecurity quiz, natural language processing simulation, and an activity logging system.

---

## Author Information

- **Name:** Mbonikazi
- **Student Number:** [Your Student Number]
- **Course:** PROG6221 - Programming 2A
- **Submission:** Part 3 / POE Final

---

## Complete Feature List

### Part 1: Foundation Features
- **Voice Greeting System**: Plays a greeting audio file (greeting.wav) when the application launches
- **ASCII Art Display**: Shows a decorative cybersecurity-themed ASCII banner in the GUI header
- **Personalised Interaction**: The chatbot asks for the user's name and uses it throughout the conversation

### Part 2: Chatbot Core Features
- **Keyword Recognition**: Detects 5+ cybersecurity keywords (password, phishing, privacy, scam, malware, 2FA) and responds with appropriate random responses
- **Sentiment Detection**: Automatically identifies when a user expresses concern or worry and provides helpful tips without requiring extra input
- **Conversation Memory**: Maintains context of the conversation and handles follow-up phrases like "tell me more" to continue topics
- **Randomised Responses**: Provides varied responses for each keyword to make conversations feel more natural

### Part 3: New Advanced Features

#### 1. Task Assistant with Reminders
- Add cybersecurity tasks with titles, descriptions, and optional reminders
- View all tasks in a clean, organised list
- Mark tasks as complete
- Delete tasks
- All tasks are stored persistently in a JSON file (tasks.json)
- Tasks auto-load when the application starts
- Integration with the chatbot - users can add tasks through natural conversation

#### 2. Cybersecurity Mini-Game (Quiz)
- 10+ questions covering essential cybersecurity topics:
  - Phishing attacks and prevention
  - Password safety and best practices
  - Safe browsing habits (HTTPS, public Wi-Fi)
  - Social engineering awareness
  - Two-factor authentication
  - Malware and ransomware
  - Privacy settings
  - Data backup strategies
- Questions displayed one at a time
- Immediate feedback with explanations after each answer
- Score tracking throughout the quiz
- Final score with motivational message

#### 3. NLP Simulation
- Intent detection from varied user phrasings
- Detects task, quiz, and log intents naturally
- Handles multiple ways of asking for the same action
- Falls back to keyword matching when NLP doesn't detect intent

#### 4. Activity Log
- Records every significant action with timestamps
- Logs task additions, completions, and deletions
- Tracks reminders set
- Records quiz starts and completions
- Logs NLP intent detections
- Displays last 5-10 entries on request
- "Show more" feature for full history

---

## Prerequisites

Before you begin, ensure you have the following installed:

| Requirement | Version |
|-------------|---------|
| Visual Studio | 2022 or newer |
| .NET Framework | 8.0 SDK |
| Newtonsoft.Json | Latest stable version |
| Windows OS | Windows 10 or 11 (recommended) |
| Audio Device | For voice greeting playback |

---

## Setup Instructions

### Step 1: Clone the Repository

Open your terminal or command prompt and run:

```bash
git clone https://github.com/Mbonikazi/CybersecurityChatbot.git
cd CybersecurityChatbot
