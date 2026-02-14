# Decision Support System (AHP Method) 📊

![Language](https://img.shields.io/badge/Language-C%23-blue)
![Framework](https://img.shields.io/badge/Framework-WPF%20(.NET)-purple)
![Algorithm](https://img.shields.io/badge/Algorithm-AHP-green)
![Status](https://img.shields.io/badge/Status-Coursework-orange)

**DSS-AHP** is a desktop application designed to solve complex Multi-Criteria Decision-Making (MCDM) problems using the **Analytic Hierarchy Process (AHP)** developed by Thomas Saaty. The system guides the user through decomposing a problem into a hierarchy, performing pairwise comparisons, and calculating the priority vectors for alternatives.

> 🎓 **Academic Context:** Developed as a 3rd-year coursework project for the "Decision Support IT" discipline.

---

## En Description

### 🧠 Algorithm & Math
The application implements the full AHP pipeline:
1.  **Decomposition:** Structuring the decision problem into a hierarchy of goals, criteria (up to 3 levels), and alternatives.
2.  **Pairwise Comparison:** Users compare elements using Saaty's 1-9 scale.
3.  **Math Engine (`PairedMatrix.cs`):**
    * Calculation of **Geometric Mean** for row vectors.
    * Normalization to obtain **Priority Vectors (Weights)**.
    * Calculation of Eigenvalues ($\lambda_{max}$).
    * **Consistency Check:** Automatic calculation of the Consistency Index (CI) and Consistency Ratio (CR). The system warns if $CR > 0.1$.
4.  **Synthesis:** Aggregating local priorities to determine global priorities for alternatives.

### ✨ Key Features
* **Dynamic UI Generation:** Comparison matrices are generated programmatically based on the number of criteria/alternatives.
* **State Persistence:** Save and Load project state (`.json`) using `Newtonsoft.Json`.
* **Validation:** Prevents calculation if matrices are incomplete or inconsistent.
* **Visualization:** Graphical representation of results with sorting options (by priority or input order).

### 🛠 Tech Stack
* **Language:** C#
* **UI Framework:** WPF (Windows Presentation Foundation)
* **Architecture:** Page-based Navigation (Start -> Criteria -> Alternatives -> Matrices -> Results).
* **Data Format:** JSON for serialization.

---

## UA Опис

### 📱 Про проект
Це десктопний додаток для розв'язання задач багатокритеріального вибору методом **Аналізу Ієрархій (МАІ)**. Програма дозволяє експертам оцінювати альтернативи за набором критеріїв, використовуючи матриці попарних порівнянь.

### ⚙️ Функціональні можливості
* **Майстер налаштування:** Покрокове введення цілі, кількості рівнів, критеріїв та альтернатив.
* **Математичне ядро:**
    * Автоматичний розрахунок вагових коефіцієнтів методом середнього геометричного.
    * Перевірка узгодженості думок експерта (розрахунок **Відношення Узгодженості / CR**).
    * Якщо $CR > 10\%$, система сигналізує про необхідність перегляду оцінок.
* **Динамічний інтерфейс:** Таблиці для введення оцінок генеруються автоматично (`Grid` у Code-behind) залежно від розмірності задачі.
* **Збереження даних:** Можливість зберегти поточний стан аналізу у файл та продовжити роботу пізніше.

### 🧮 Приклад застосування
В рамках роботи розглядалася задача **"Вибір системи голосування"** (з альтернативами: Паперова, Електронна, Біометрична тощо). Програма дозволяє визначити найкращий варіант, враховуючи такі критерії як *Безпека*, *Вартість*, *Швидкість* та *Зручність*.

![Example of Problem](./screenshots/image1.png)

---

## 📸 Screenshots / Скріншоти

### 1. Setup & Criteria (Налаштування)
| Problem Definition | Criteria & Alternatives Input |
|:---:|:---:|
| ![Problem Definition](./screenshots/image2.png) ![Problem Definition](./screenshots/image3.png) |  ![Criteria Input](./screenshots/image4.png) ![Alternatives Input](./screenshots/image5.png) |

### 2. Pairwise Comparison (Попарні порівняння)
| Criteria Matrix | Alternatives Matrix |
|:---:|:---:|
| ![Criteria Matrix](./screenshots/image11.png) ![Criteria Matrix](./screenshots/image22.png) | ![Alternatives Matrix](./screenshots/image27.png) ![Alternatives Matrix](./screenshots/image28.png) |
| *Calculates weights & consistency* | *Dynamic grid generation* |

### 3. Results (Результати)
| Final Ranking |
|:---:|
| ![Final Ranking](./screenshots/image29.png) |
| *Global priorities visualization* |

---

### 🚀 How to Run
1.  **Clone the repository.**
2.  Open `DSS_Lab1.sln` in **Visual Studio**.
3.  Restore NuGet packages (specifically `Newtonsoft.Json`).
4.  Build and Run (F5).

### 👤 Author
**Dmytro Cheshenko**

Student of Oles Honchar Dnipro National University

Faculty of Applied Mathematics and Information Technologies
