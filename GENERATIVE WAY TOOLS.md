# Introduction
First, I would understand the task and decide the better archicteture for it. It seems to be a small application so we can build it on a light way to save resources. So, my first approach would be select the frameworks to use and the database. I would select .net9 and react because they are my main skills. And for the database I would select the sqlite because it is easy to configure and how this application will be small and will not need a scalability. I have the habit to create a CLAUDE.md file where I say all my preferences for the application, is there that I tell to the agent that I want to use some patterns that I use like Repository Pattern and others instruction to the agent, . For example, for the modal User, I don't like to call the primary key Id as just Id, I prefer to call it as UserId. Other information that I store on the CLAUDE.md is how I want to make the test from the application. So I tell all my needs on this file and I tell to the agent to follow it. Other pattern that I have in my all aplications is to use a guid as the id type.

My prefer GenAI coding tool is Claude Code. I don't like when the agent writes the code without my interation, so I love the plan mode  Claude Code has that just tell to you everything and how he will do. I can read the plan mode and say to the agent to start the task. I like to read everything that he does because I can interfere if I see something wrong.

and that would be the prompt that I would use for this task:

Hi, you are a senior developer with knowledge about the most useful patterns available and following the patterns and other advices on the CLAUDE.md file , create a application for me using .net 9 as the backend developer and react as the frontend that simulates a simples task management. I need a full CRUD and this is how the task should look:
{
    title: "string",
    description: "string",
    status: "string",
    due_date: "date",
    userId: "guid"
}

Each task should be associated with a user.
{
    name: "string",
    email: "string"
}

# Result

[App Ready](./assets/image.png)