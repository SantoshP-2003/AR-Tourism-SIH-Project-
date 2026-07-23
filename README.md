# 🏛️ AR Cultural Heritage – Augmented Reality Tourism Platform

<div align="center">

![AR](https://img.shields.io/badge/Augmented%20Reality-Unity-blue?style=for-the-badge)
![Unity](https://img.shields.io/badge/Unity-3D-black?style=for-the-badge&logo=unity)
![AR Foundation](https://img.shields.io/badge/AR%20Foundation-Cross--Platform-green?style=for-the-badge)
![Android](https://img.shields.io/badge/Android-ARCore-success?style=for-the-badge&logo=android)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**Immersive Augmented Reality platform for cultural heritage exploration,  
digital preservation, and interactive learning**

[Demo](#-demo) • [Features](#-features) • [Architecture](#-architecture) • [Tech Stack](#-technology-stack) • [APK Download](#-download-apk) • [Contributors](#-Contributors)

</div>

---

## 🎯 Overview

**AR Cultural Heritage** is a mobile Augmented Reality application that enables users to **explore historical monuments in a fully immersive AR environment**.  
The platform digitally preserves culturally significant sites and transforms traditional, static learning into an **interactive and visual experience**.

**Users can:**
- Select a heritage site from the app
- Load optimized 3D monument models
- Explore monuments in Augmented Reality
- Read historical facts, descriptions, and stories
- Interact with monuments through intuitive AR navigation

---

## 🏆 What Makes This Project Unique

- 🏛️ **Digital preservation** of cultural heritage monuments
- 📱 **Real-time AR exploration** on mobile devices
- 🎓 **Immersive learning** via visual storytelling
- ⚡ **Optimized 3D models** for smooth performance
- 🌍 **Scalable and cloud-ready architecture**

---

## 📊 Demo

### 🏠 Home Screen
<img src="AR-Cultural-Heritage/docs/screenshots/home.jpeg" width="250"/>

---

### 📋 Main Menu – Heritage Site Selection
<img src="AR-Cultural-Heritage/docs/screenshots/menu.jpeg" width="250"/>

---

### 🏛️ AR Exploration Experience
<p align="center">
  <img src="AR-Cultural-Heritage/docs/screenshots/ar-view-1.jpeg" width="250"/>
  <img src="AR-Cultural-Heritage/docs/screenshots/ar-view-2.jpeg" width="250"/>
  <img src="AR-Cultural-Heritage/docs/screenshots/ar-view-3.jpeg" width="250"/>
</p>

---

### 📖 Informational Overlay (Facts & Descriptions)
<img src="AR-Cultural-Heritage/docs/screenshots/des.jpeg" width="250"/>

---

## ✨ Features

### 🧭 **Interactive AR Navigation**
- Real-world aligned AR models
- Directional navigation cues
- Seamless movement within monument spaces

### 📚 **Cultural & Historical Learning**
- Informational overlays with facts and stories
- Educational descriptions integrated into AR view
- Designed for students, tourists, and educators

### ⚙️ **Performance Optimized**
- Decimated and compressed 3D models
- Optimized textures and assets
- Smooth experience on ARCore-supported devices

### 📱 **Mobile-First Design**
- Intuitive UI/UX
- Touch-based interactions
- Lightweight APK-based deployment

---

## 🔄 User Case Flow

<img src="AR-Cultural-Heritage/docs/flows/flow.png" width="650"/>

**Flow Summary:**
1. Open the application
2. Select a heritage site
3. Download / load the 3D model
4. Explore the monument in AR
5. View descriptions, facts & stories
6. Learn and interact

---

## 🏗️ Architecture

<img src="AR-Cultural-Heritage/docs/architecture/arch.png" width="650"/>

### Architecture Overview
- **Mobile App:** Unity-based AR application
- **AR Framework:** AR Foundation (cross-platform support)
- **Backend Services:** Firebase (authentication & sync)
- **Cloud Storage:** AWS with CDN for scalable asset delivery
- **UX Design:** Immersive AR storytelling and guided tours

---

## 🔧 Backend 

<img src="AR-Cultural-Heritage/backend/backend.png" width="650"/>

### Backend Overview

The backend layer supports **data synchronization, scalability, and future expansion** of the AR Cultural Heritage platform.

While the current application focuses on **local AR experiences**, the backend architecture is designed to support:

- Cloud-hosted 3D assets
- User data synchronization
- Scalable content delivery
- Offline-first AR experiences with caching

### Backend Components

- **Firebase**
  - Authentication (future-ready)
  - Real-time data sync
- **AWS (S3 + CDN)**
  - Storage of optimized 3D models
  - Fast global delivery of AR assets
- **Cloud-Ready Design**
  - Enables future analytics
  - Supports dynamic content updates

> 🔒 Backend source code is intentionally excluded to protect configurations and follows industry-standard documentation practices.


## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| AR Engine | Unity 3D |
| AR SDK | AR Foundation |
| Programming Language | C# |
| 3D Modeling | Blender |
| Backend | Firebase |
| Cloud Storage | AWS + CDN |
| Platform | Android (ARCore) |

---

## 📁 Project Structure

```
ar-cultural-heritage/
├── apk/                    # Android APK (via GitHub Releases)
├── docs/
│   ├── architecture/       # System architecture diagram
│   ├── flows/             # User & technical flow diagrams
│   └── screenshots/       # Application screenshots
├── unity-scripts/         # Core Unity C# scripts
├── backend/               # Backend overview & configs
├── 3d-assets/             # Sample optimized 3D assets
├── README.md
├── LICENSE
└── .gitignore
```

---

## 📱 Download APK

👉 **Download the latest Android APK from GitHub Releases**

- APK Size: ~200 MB
- Platform: Android
- App Name: AR-Cultural-Heritage-v1.0.apk
- Android Version: 9.0+

> The APK is distributed via GitHub Releases to comply with repository size limits.

---

## 🧩 Source Code Availability

The complete Unity project (~4 GB) is **not included** in this repository due to GitHub size constraints.

### Included in this repository:
- Core Unity **C# scripts**
- Architecture and workflow documentation
- Optimized sample assets
- Fully installable Android APK

This approach follows **industry best practices** for Unity & AR projects.

---

## 🚀 Future Enhancements

- iOS (ARKit) support
- Multi-language cultural narration
- AR glasses / headset compatibility
- Dynamic cloud-based content updates

---

## 👥 Contributors

### **Vigneshwaran N M**

🔗 [GitHub](https://github.com/Vigneshwaran-NM)
🔗 [LinkedIn](https://www.linkedin.com/in/vigneshwaran-nm)

---

### **Santosh P**

🔗 [GitHub](https://github.com/SantoshP-2003)
🔗 [LinkedIn](https://www.linkedin.com/in/santosh-p-673767302)

---

### **Vijay P**

🔗 [GitHub](https://github.com/vijayp092105)
🔗 [LinkedIn](https://www.linkedin.com/in/vijay-p-79793a359)

---

### **Sathish Reddy Manne**

🔗 [GitHub](https://github.com/sathishreddymanne)
🔗 [LinkedIn](https://www.linkedin.com/in/sathishreddymanne/)

---

## 📄 License

This project is licensed under the **MIT License**.  
See the [LICENSE](LICENSE) file for details.

---

