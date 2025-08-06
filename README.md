**Task #6** (the last before the course project)

Web-application (use the stack of your group).

Implement a "collaborative _presentation_ software" for everyone. 

No registration or authentication, all users have immediate access to the "presentations" list (the user only provides arbitrary nick-name to enter).

Each user can create presentation or join existing presentation. Presentation creator can see the list of the connected users (let's say on the right) and can make any other users "Editors" (or switch them back to "Viewers").

Viewer can only view the collaborative work (no editing tools).

Several editors can edit the same or different slides 
(only creator can add new slides or remove them). When somebody edit something, it appears to other users "immediately" (there may be a slight delay, you can either poll the server or preferably use websockets). 

Everything edited on the slides is stored "forever" (if user joins this presentation later, he/she sees everything what was created before).

Slide area should fill the whole window (except the top tool panel, left slides panel and right users panel) and scale/scroll adequately.

At least, add possiblity to add _editable, movable text blocks with markdown formatting_.

Of course, in the presentation software there should be "present" mode.

> ***The most important part is how accurate will your app looks — does it look like a ready-to-market solution or like a student-practice?***

**Try to make it accurate, consistent, looking like a business-ready application.**

I know there will be one or two people who try to submit something ugly like, 'But it works—look, there’s a page with a button!' Please don’t. Make it worth the time spent.

Tags: _tasks_


Optional requirement (each will increase the grade):
* Ability to erase previously draw elements.
* Undo/Redo.
* Multiple additional shapes ("rectangle", "circle", "arrow" etc.) with colors.
* Images.
* Zoom in/out functionality.
* Preview thumbnail image of the first slide in the presentation list.
* Animations and transitions.
* Export to PDF option.

> Please, note that you don't need to write low level code for mouse event tracking positions on a canvas or something like this. USE LIBRARIES FOR EVERYTHING.

**How to submit the solution**
Send to p.lebedev@itransition.com:
* Full name.
* Github link.
* Link to the deployed project.
* Recorded video with features demonstration (please, do not narrate it, just send a video without audio).

You may work on this task up to 07.08.2025. It possible that you don't complete this task, it's OK, there is a very little time, but try at least to start working on it (it would be nice if you will be able to demonstarte that you have started).
