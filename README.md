# ChatApp

## Creators

---
- [Marcus Inkerö](https://github.com/myraninkero)
- [Mikael Karlsson](https://github.com/maajkan1)

## Brief description of the program.

---
ChatApp is a client-based console application for a Socket.IO server where the user can chat with others in real time. 
When the program starts, the user is asked to enter their name and a desired channel to join.
When this is done, the user is connected to the server and ChatApp will now listen for events with the same name as the entered channel name.
In addition to this, ChatApp also listens for the user's name, precisely so that you can send direct messages to each other.

ChatApp is compatible with other client-based console applications if they all use the same data structure.

## Commands and how they work

---
- ```/leave <channel>``` Leaves the current channel and goes to main menu.
- ```/join <channel>``` Joins a channel.
- ```/history ``` Gives you prompt for which room you wanna check for history and how many messages.
- ```/dm <user> <message>``` Sends a direct message to the user and automatically renders the private chat.
-  ```/exit ``` Exits the console-app in a clean way.

## How to navigate the app

---
To allow the user to navigate in ChatApp, commands are used. 
Since ChatApp has user-friendliness in mind, the UI is designed to allow users to see which commands can be used. 
Regardless of where the user is in ChatApp, the commands will appear in a box above the chat.

## Challenges

---
### Initial Challenge:
> Setting up the project and the base was already done and handled by our teacher Ahmad.  
> We then needed to use the techniques we learned to make this application and use OOP (Object Oriented Programming).  
> At first we tried to do too much and forgot about the important saying in programming KISS (Keep It Simple Stupid).  
> We got lost in the code, and halfway we had to scrap the project and start over.

### Bringing it home
> After we scrapped the project and started over it started to be "fun" again and much easier.  
> Instead of doing too much we simplified it and kept the same functions as we had before.  
> It because much easier to work together, and the end product is something we feel works great.


## Lessons

---
We did plan the project and decided what features we wanted to have, but did not go over the technological
aspect of every class/type. That made it hard and confusing, and caused alot of problems.  

Planning is key, take an extra two hours instead of rebuilding the whole project.
Of course, we used a lot of the existing code in this, but would have been more smooth sailing if we did it
right from the start.

We are both happy with the application and learned so much about C#, OOP, types, Lists and so on.
