# ?? TODO-LIST CRUD SYSTEM - USER MANUAL
## PF101 Rework - Final Project

---

## ?? TABLE OF CONTENTS
1. [Introduction](#introduction)
2. [System Requirements](#system-requirements)
3. [Getting Started](#getting-started)
4. [User Interface Overview](#user-interface-overview)
5. [Features & Functions](#features--functions)
6. [Step-by-Step Operations](#step-by-step-operations)
7. [Troubleshooting](#troubleshooting)
8. [Tips & Best Practices](#tips--best-practices)

---

## ?? INTRODUCTION

### What is the TODO-LIST CRUD System?
The TODO-LIST CRUD System is a task management application built with Visual Basic .NET that allows users to:
- **Create** new tasks
- **Read** and view all tasks
- **Update** existing tasks
- **Delete** completed or unwanted tasks

### Key Features
? Colorblind-friendly interface with high contrast  
? Real-time search functionality  
? Priority-based task organization (Low, Medium, High)  
? Status tracking (Pending, Done)  
? Due date management  
? Database-driven persistent storage  

---

## ?? SYSTEM REQUIREMENTS

### Minimum Requirements
- **Operating System:** Windows 10 or later
- **Framework:** .NET 8.0 Runtime
- **Database:** ODBC-compatible database (MySQL, SQL Server, Access, PostgreSQL)
- **RAM:** 2 GB minimum (4 GB recommended)
- **Display:** 1280×720 resolution (1920×1080 recommended)

### Database Setup
Before using the application, ensure:
1. ODBC Data Source named **"JonasDB"** is configured
2. Database contains a **tasks** table with the following structure:

```sql
CREATE TABLE tasks (
    task_id INT PRIMARY KEY AUTO_INCREMENT,
    task_name VARCHAR(255) NOT NULL,
    description TEXT,
    due_date DATE,
    priority VARCHAR(50),
    status VARCHAR(50) DEFAULT 'Pending'
);
```

---

## ?? GETTING STARTED

### Accessing the TODO-LIST Application

1. **Launch PF101 Rework Application**
   - Double-click the application executable

2. **Navigate to Finals Section**
   - Click on **"Finals"** from the main menu
   - Select **"Week 16"** or **"Week 14-15"** (depending on layout)

3. **Open TODO-LIST**
   - Click on the **Final Project** button
   - The TODO-LIST CRUD interface will open

---

## ??? USER INTERFACE OVERVIEW

### Layout Components

```
???????????????????????????????????????????????????????????????
?                    TO-DO LIST CRUD                          ?
?                    Made by Jonas                            ?
???????????????????????????????????????????????????????????????
?  ????????????????????  ?????????????????????????????????????
?  ?  ADD/EDIT TASK   ?  ?         ALL TASK                 ??
?  ????????????????????  ?  Search name: [____________]     ??
?  ?                  ?  ?                                   ??
?  ? Task Name:       ?  ?  [Task Data Grid View]           ??
?  ? [____________]   ?  ?  ID | Name | Description | Date  ??
?  ?                  ?  ?  Priority | Status                ??
?  ? Description:     ?  ?                                   ??
?  ? [____________]   ?  ?                                   ??
?  ?                  ?  ?                                   ??
?  ? Due Date:        ?  ?                                   ??
?  ? [MM/DD/YYYY]     ?  ?                                   ??
?  ?                  ?  ?  [Save]          [Cancel]        ??
?  ? Priority:        ?  ?????????????????????????????????????
?  ? [Select?]        ?                                       ?
?  ?                  ?                                       ?
?  ? Status:          ?                                       ?
?  ? [Select?]        ?                                       ?
?  ????????????????????                                       ?
?  ? [Add Task]       ?                                       ?
?  ? [Update Task]    ?                                       ?
?  ? [Delete Task]    ?                                       ?
?  ? [Clear Fields]   ?              [Close]                 ?
?  ????????????????????                                       ?
???????????????????????????????????????????????????????????????
```

### Color Scheme (Colorblind-Friendly)

| Element | Color | RGB Value | Purpose |
|---------|-------|-----------|---------|
| **Header** | Dark Blue-Gray | (52, 73, 94) | Main title bar |
| **Background** | Light Gray | (240, 242, 245) | Main panel |
| **Panels** | White/Light Gray | (236, 240, 241) | Side panels |
| **Add Button** | Green | (39, 174, 96) | Create action |
| **Update Button** | Orange | (243, 156, 18) | Modify action |
| **Delete Button** | Red | (231, 76, 60) | Remove action |
| **Save Button** | Blue | (41, 128, 185) | Confirm action |
| **Text** | Dark Gray | (52, 73, 94) | Primary text |

---

## ?? FEATURES & FUNCTIONS

### 1. **Add/Edit Task Panel (Left Side)**

#### Input Fields
- **Task Name** (Required)
  - Text field for the task title
  - Maximum 255 characters
  - Example: "Complete project documentation"

- **Description** (Required)
  - Multi-line text area for task details
  - No character limit
  - Example: "Write comprehensive user manual for CRUD system"

- **Due Date** (Required)
  - Calendar date picker
  - Format: MM/DD/YYYY
  - Defaults to today's date

- **Priority** (Required)
  - Dropdown menu with options:
    - **Low** - Non-urgent tasks
    - **Medium** - Standard priority
    - **High** - Urgent/important tasks

- **Status** (Conditional)
  - Dropdown menu with options:
    - **Pending** - Task not started or in progress
    - **Done** - Task completed
  - ?? **Note:** Disabled when adding new tasks (auto-set to Pending)

#### Action Buttons

| Button | Color | Function | When Enabled |
|--------|-------|----------|--------------|
| **Add Task** | Green | Opens form to create new task | Always (when not editing) |
| **Update Task** | Orange | Opens form to modify selected task | When a task is selected |
| **Delete Task** | Red | Permanently removes selected task | When a task is selected |
| **Clear Fields** | Gray | Resets all input fields | When adding/editing |
| **Save** | Blue | Commits changes to database | When adding/editing |
| **Cancel** | Gray | Discards changes and exits edit mode | When adding/editing |

### 2. **Task List Panel (Right Side)**

#### Data Grid View
Displays all tasks in a table format with columns:
- **ID** - Unique task identifier
- **Name** - Task title
- **Description** - Task details
- **Due Date** - Target completion date
- **Priority** - Urgency level
- **Status** - Current state

#### Search Functionality
- **Search Name** field at the top
- Real-time filtering as you type
- Searches task names
- Case-insensitive

#### Navigation
- **Close Button** - Exits the TODO-LIST application
- Returns to Finals selection screen

---

## ?? STEP-BY-STEP OPERATIONS

### ? CREATING A NEW TASK

1. **Click the "Add Task" button**
   - Green button on the left panel
   - Input fields will become active
   - Status dropdown will be disabled (new tasks are always "Pending")

2. **Fill in the required fields:**
   ```
   Task Name:     "Complete final project"
   Description:   "Finish CRUD system and submit documentation"
   Due Date:      Select from calendar (e.g., 12/31/2024)
   Priority:      Select "High" from dropdown
   ```

3. **Review your input**
   - Ensure all fields are filled
   - Check for typos
   - Verify the due date is correct

4. **Click "Save"**
   - The task will be added to the database
   - Success: Task appears in the grid
   - Error: Message box shows what's missing

5. **Verify the new task**
   - Look for your task in the "All Task" grid
   - Check that all information is correct

### ?? VIEWING TASKS

#### View All Tasks
- All tasks are displayed automatically in the data grid
- Scroll through the list to see all entries

#### Search for Specific Tasks
1. Click in the **"Search name"** text box
2. Start typing the task name
3. Results filter automatically as you type
4. Clear the search box to see all tasks again

#### Sort Tasks (Using Grid)
- Click on any column header to sort
- Click again to reverse sort order
- Examples:
  - Click "Priority" to group by urgency
  - Click "Due Date" to see upcoming deadlines
  - Click "Status" to separate Pending/Done tasks

### ?? UPDATING AN EXISTING TASK

1. **Select the task to update**
   - Click anywhere on the task row in the grid
   - The row will be highlighted
   - Task ID is stored internally

2. **Click "Update Task" button**
   - Orange button on the left panel
   - Confirmation dialog appears: "Are you sure you want to update this task?"
   - Click **"Yes"** to proceed or **"No"** to cancel

3. **Modify the fields**
   - All task details load into the input fields
   - Change any fields you need to update
   - Status dropdown is now enabled (can mark as Done)
   - Example: Change priority from "Low" to "High"

4. **Click "Save"**
   - Changes are committed to the database
   - Updated task appears in the grid with new information
   - Fields are cleared automatically

5. **Option: Click "Cancel"**
   - Discards all changes
   - Returns to view mode without saving

### ? DELETING A TASK

1. **Select the task to delete**
   - Click on the task row in the grid
   - Ensure you've selected the correct task

2. **Click "Delete Task" button**
   - Red button on the left panel
   - ?? **Warning:** This action cannot be undone!

3. **Confirm deletion**
   - Dialog appears: "Are you sure you want to delete this task?"
   - Click **"Yes"** to permanently delete
   - Click **"No"** to cancel

4. **Verify deletion**
   - Task is removed from the grid immediately
   - Database is updated
   - Task ID cannot be reused

### ?? CLEARING INPUT FIELDS

**When to use:**
- You want to start fresh while adding a task
- You've made a mistake and want to clear everything

**How to clear:**
1. Click the **"Clear Fields"** button (gray button)
2. All input fields are reset:
   - Text boxes are emptied
   - Due date resets to today
   - Dropdowns reset to "Select..."
3. You can now enter new information

?? **Note:** This does NOT delete tasks from the database, only clears the input form.

### ?? EXITING THE APPLICATION

1. **Click the "Close" button**
   - Blue button in the top-right corner
   - Located next to the title

2. **Application behavior:**
   - ? Closes the TODO-LIST window
   - ? Returns to Finals selection screen
   - ? Main application remains open
   - ? All data is saved in the database

---

## ??? TROUBLESHOOTING

### Common Issues & Solutions

#### ? **"Database Connection Error"**
**Problem:** Cannot connect to the database  
**Solutions:**
1. Verify ODBC Data Source "JonasDB" is configured
   - Open **ODBC Data Source Administrator** (64-bit)
   - Check if "JonasDB" DSN exists
2. Ensure database server is running
3. Check database credentials
4. Test connection in ODBC administrator

#### ? **"Fill in all text fields" or "Please select an option"**
**Problem:** Required field validation failed  
**Solutions:**
1. Check that **Task Name** is not empty
2. Check that **Description** is not empty
3. Select a **Priority** from the dropdown (Low/Medium/High)
4. If updating, select a **Status** (Pending/Done)
5. Ensure **Due Date** is selected

#### ? **"Please select a task to update/delete"**
**Problem:** No task is selected in the grid  
**Solutions:**
1. Click on a row in the data grid view
2. Ensure the row is highlighted
3. Try clicking on the task ID column
4. Refresh the task list if needed

#### ?? **Task not appearing after adding**
**Problem:** Save was successful but task doesn't show  
**Solutions:**
1. Clear the search box (might be filtered)
2. Scroll down in the data grid
3. Click the "Add Task" button to refresh the view
4. Check database directly to verify data was saved

#### ?? **Cannot edit Status when adding new task**
**Problem:** Status dropdown is disabled  
**Solutions:**
- This is **intentional behavior**
- New tasks are automatically set to "Pending"
- You can only change status when **updating** an existing task
- This prevents creating tasks marked as "Done" from the start

#### ?? **Search not working**
**Problem:** Typing in search box shows no results  
**Solutions:**
1. Ensure you're typing in the "Search name" field
2. Try clearing the search and typing again
3. Search is case-insensitive but must match task name
4. If issue persists, close and reopen the application

---

## ?? TIPS & BEST PRACTICES

### Task Organization

? **Use meaningful task names**
```
? BAD:  "Task 1"
? GOOD: "Submit project report to professor"
```

? **Write detailed descriptions**
```
? BAD:  "Do homework"
? GOOD: "Complete exercises 1-15 on page 234, focusing on CRUD operations and database queries"
```

? **Set realistic due dates**
- Don't set all tasks for today
- Plan ahead with appropriate deadlines
- Update due dates if priorities change

? **Use priority effectively**
- **High:** Deadlines within 1-2 days, critical tasks
- **Medium:** Normal tasks, deadlines within a week
- **Low:** Future tasks, non-urgent items

### Workflow Recommendations

1. **Daily Review**
   - Check tasks every morning
   - Update priorities as needed
   - Mark completed tasks as "Done"

2. **Regular Cleanup**
   - Delete old completed tasks periodically
   - Archive important completed tasks (keep "Done" status)
   - Update descriptions with progress notes

3. **Search Efficiently**
   - Use keywords from task names
   - Search for partial names (e.g., "proj" finds "Final Project")
   - Clear search to see all tasks again

4. **Before Closing**
   - Review your task list one final time
   - Ensure all changes are saved
   - No need to manually save - all actions commit immediately

### Keyboard Shortcuts & Quick Tips

| Action | Quick Method |
|--------|--------------|
| Add new task | Click "Add Task" ? Fill fields ? Save |
| Quick update | Click row ? Update ? Change field ? Save |
| Quick delete | Click row ? Delete ? Confirm |
| Clear form | Click "Clear Fields" anytime |
| Cancel editing | Click "Cancel" to discard changes |
| Close app | Click "Close" button (top-right) |

### Data Entry Best Practices

? **Be consistent with naming**
```
If you use "Complete" for some tasks, use it for all:
- "Complete project documentation"
- "Complete homework assignment"
- "Complete code review"
```

? **Use priority to drive daily focus**
```
Morning routine:
1. Filter by "High" priority
2. Work on urgent tasks first
3. Move to "Medium" tasks after
```

? **Update status regularly**
```
As you work:
- Keep "Pending" for active tasks
- Mark "Done" only when truly complete
- Update tasks daily to track progress
```

---

## ?? UNDERSTANDING THE DATA GRID

### Column Descriptions

| Column | Type | Description | Example |
|--------|------|-------------|---------|
| **ID** | Number | Auto-generated unique identifier | 1, 2, 3... |
| **Name** | Text | Task title (max 255 chars) | "Write user manual" |
| **Description** | Text | Detailed task information | "Create comprehensive guide..." |
| **Due Date** | Date | Target completion date | "12/31/2024" |
| **Priority** | Text | Urgency level | "High", "Medium", "Low" |
| **Status** | Text | Current state | "Pending", "Done" |

### Row Selection
- **Single-click** on any cell in a row to select it
- Selected row is highlighted
- Selection is required for Update/Delete operations
- Click different rows to change selection

### Sorting
- **Click column headers** to sort ascending
- **Click again** to sort descending
- **Click a third time** to remove sorting

---

## ?? IMPORTANT WARNINGS

### Data Safety

?? **No Undo for Deletions**
- Once you delete a task and confirm, it's permanently removed
- Always double-check before clicking "Yes" on delete confirmation

?? **Database Connection Required**
- Application requires active database connection
- Cannot work offline
- Save immediately stops if connection is lost

?? **Unsaved Changes**
- When adding/editing, changes are NOT saved until you click "Save"
- Clicking "Cancel" discards all changes
- Clicking "Close" while editing discards changes

### Field Validation

?? **All fields are required** (except Status when adding)
- Empty fields trigger error messages
- Application prevents saving incomplete tasks
- Fill all fields before clicking "Save"

---

## ?? SUPPORT & CONTACT

### Getting Help
If you encounter issues not covered in this manual:

1. **Check the Troubleshooting section** above
2. **Verify system requirements** are met
3. **Check database connection** via ODBC administrator
4. **Review error messages** carefully for clues

### Application Information
- **Name:** TO-DO LIST CRUD System
- **Version:** PF101 Rework - Final Project
- **Developer:** Jonas
- **Framework:** .NET 8.0
- **Database:** ODBC (MySQL/SQL Server/Access/PostgreSQL)

---

## ?? QUICK REFERENCE CARD

### Essential Operations

| Task | Steps |
|------|-------|
| **Add Task** | Add Task ? Fill form ? Save |
| **Update Task** | Click row ? Update Task ? Yes ? Edit ? Save |
| **Delete Task** | Click row ? Delete Task ? Yes |
| **Search** | Type in "Search name" box |
| **Clear Form** | Click "Clear Fields" |
| **Close App** | Click "Close" button |

### Button Colors

| Color | Action | Safety |
|-------|--------|--------|
| ?? Green | Add | Safe |
| ?? Orange | Update | Safe with confirmation |
| ?? Red | Delete | Dangerous - permanent! |
| ?? Blue | Save/Close | Safe |
| ? Gray | Clear/Cancel | Safe |

### Status Reference

| Status | Meaning | When to Use |
|--------|---------|-------------|
| **Pending** | Not done | Default for new tasks, work in progress |
| **Done** | Completed | Task is finished, no more work needed |

### Priority Reference

| Priority | Use For | Example |
|----------|---------|---------|
| **High** | Urgent, due soon | "Submit project by tomorrow" |
| **Medium** | Normal tasks | "Study for next week's exam" |
| **Low** | Future tasks | "Plan summer vacation" |

---

## ?? GLOSSARY

- **CRUD** - Create, Read, Update, Delete (basic data operations)
- **DSN** - Data Source Name (database connection identifier)
- **ODBC** - Open Database Connectivity (database connection standard)
- **Data Grid View** - Table displaying all tasks
- **Validation** - Checking that required fields are filled
- **Status** - Current state of a task (Pending/Done)
- **Priority** - Urgency level of a task (Low/Medium/High)

---

## ?? APPENDIX: DATABASE SCHEMA

### Tasks Table Structure

```sql
TABLE: tasks
??????????????????????????????????????????????????????????????
? Column      ? Type         ? Null     ? Default ? Key      ?
??????????????????????????????????????????????????????????????
? task_id     ? INT          ? NOT NULL ? AUTO    ? PRIMARY  ?
? task_name   ? VARCHAR(255) ? NOT NULL ? NULL    ?          ?
? description ? TEXT         ? NULL     ? NULL    ?          ?
? due_date    ? DATE         ? NULL     ? NULL    ?          ?
? priority    ? VARCHAR(50)  ? NULL     ? NULL    ?          ?
? status      ? VARCHAR(50)  ? NULL     ? Pending ?          ?
??????????????????????????????????????????????????????????????
```

### Sample Data

```sql
INSERT INTO tasks (task_name, description, due_date, priority, status) 
VALUES 
('Complete final project', 'Finish CRUD system implementation', '2024-12-31', 'High', 'Pending'),
('Study for midterm', 'Review chapters 1-10', '2024-11-15', 'Medium', 'Pending'),
('Clean workspace', 'Organize desk and files', '2024-10-30', 'Low', 'Done');
```

---

## ?? LEARNING OUTCOMES

By using this TODO-LIST CRUD System, you will learn:

? **Database Operations**
- Creating records (INSERT)
- Reading/displaying data (SELECT)
- Updating records (UPDATE)
- Deleting records (DELETE)

? **User Interface Design**
- Form validation
- User feedback (message boxes)
- Colorblind-friendly design
- Intuitive navigation

? **Data Management**
- Task prioritization
- Status tracking
- Search functionality
- Date handling

---

**END OF USER MANUAL**

---

*For technical support or questions, please refer to the system administrator or course instructor.*

**Version:** 1.0  
**Last Updated:** 2024  
**Created by:** Jonas  
**Project:** PF101 Rework - Final Project  
