using Portfolio.Models;

namespace Portfolio.Services;

public class PortfolioService
{
    public IReadOnlyList<ProjectItem> GetProjects() => [
        new(
            Title: "Social Media Web App",
            Problem: "Standard social media authentication relies on static checks that struggle to adapt to suspicious login behavior, while users also need timely, reliable activity updates.",
            Approach: "Implemented an ML-based Risk-Adaptive Authentication algorithm grounded in our research paper, built the real-time notification feature, and authored the authentication section and overall technical documentation.",
            Result: "Delivered a full-stack social media platform with stronger, risk-aware account security, responsive user notifications, and well-documented architecture backed by published research.",
            Technologies: "React 19, TypeScript, Node.js, Express 5, PostgreSQL (Neon), Drizzle ORM, Better Auth, Tailwind CSS",
            RepoUrl: "https://github.com/areebhaider-dev/social-media-web-app-final-year-project"
        ),
        new(
            Title: "Slate",
            Problem: "When multiple people edit the same workspace at once, changes can overwrite each other or fall out of sync.",
            Approach: "Built a real-time shared workspace that syncs edits live across users and keeps everyone looking at the same version.",
            Result: "Teams can collaborate smoothly at the same time with consistent state and clear change tracking.",
            Technologies: "C#, .NET, Blazor, SignalR",
            RepoUrl: "https://github.com/areebhaider-dev/slate",
            Pending: true
        ),
        new(
            Title: "Foundry",
            Problem: "Connecting AI assistants to real company documents and tools often leads to wrong answers or messy, hard-to-maintain workflows.",
            Approach: "Built a platform that organizes document search and AI agent steps in one reliable flow using .NET and a vector database.",
            Result: "AI responses stay grounded in actual data and complex multi-step tasks are easier to test, monitor, and reuse.",
            Technologies: "C#, .NET, Blazor, AI, Vector DB",
            RepoUrl: "https://github.com/areebhaider-dev/foundry",
            Pending: true
        ),
        new(
            Title: "Chronos",
            Problem: "Running lots of background jobs across multiple servers can cause tasks to run twice, drop during crashes, or slow down quietly.",
            Approach: "Built a task scheduler that queues jobs safely, prevents duplicate runs, and tracks live latency and system health.",
            Result: "High-volume tasks run reliably through failures, and bottlenecks are easy to spot before they affect users.",
            Technologies: "C#, .NET, gRPC, Kafka, Kubernetes",
            RepoUrl: "https://github.com/areebhaider-dev/chronos",
            Pending: true
        )    
      ];

    public IReadOnlyList<ExperienceItem> GetExperiences() => [
        new(
            Role: "Team Engineer — Backend & Feed Architecture (Final Year Capstone)",
            Problem: "Students lacked a dedicated, clutter-free campus social platform—announcements, club updates, and peer discussions were scattered across noisy group chats, and feeds easily became stale or duplicated under bursty campus activity.",
            Approach: "Collaborated with a team on a campus social media web application featuring cursor-based feed pagination, idempotent write endpoints, optimistic client updates, and role-based moderation for student clubs and admins.",
            Result: "Shipped a responsive, campus-focused platform with deterministic feed ordering, clean API boundaries across teammates' modules, and verified final-year demo and load-test results.",
            Source: "https://puconnect.akilkhatri.me/"
        )
        // new(
        //     Role: "Creator & Backend Engineer — Chronos",
        //     Problem: "Running lots of background jobs across multiple servers can cause tasks to run twice, drop during crashes, or slow down quietly.",
        //     Approach: "Built a distributed task scheduler with idempotent execution, safe queueing, and live latency and health telemetry.",
        //     Result: "High-volume jobs recover cleanly from node failures, and bottlenecks surface before they degrade user traffic."
        // ),
        // new(
        //     Role: "Creator & Full-Stack Engineer — Slate",
        //     Problem: "Multi-user workspaces easily drift out of sync, overwrite edits, or feel sluggish under concurrent updates.",
        //     Approach: "Designed a real-time collaborative workspace with deterministic state synchronization and isolated UI components.",
        //     Result: "Concurrent edits stay consistent with low perceived latency and predictable rendering across views."
        // ),
        // new(
        //     Role: "Creator & Systems Engineer — Foundry",
        //     Problem: "AI agent workflows and retrieval pipelines often turn into brittle scripts with poor traceability and inconsistent outputs.",
        //     Approach: "Structured an orchestration layer that standardizes tool execution, context retrieval, and step-level observability.",
        //     Result: "Multi-step agent runs are easier to debug, reproduce, and evolve without rewriting core application logic."
        // )
    ];

    public IReadOnlyList<ServiceItem> GetServices() => [
        new(
            Title: "Backend Architecture & API Development",
            Deliverables: "Production .NET Web APIs (REST/gRPC), distributed background job processing, relational schema design, authentication, and structured observability.",
            IdealFor: "Engineering teams requiring resilient server-side infrastructure, clean service boundaries, or stabilization of critical background workflows.",
            Pricing: "Custom quote · Fixed-scope or retainer"
        ),
        new(
            Title: "Full-Stack Web Applications (.NET & Blazor)",
            Deliverables: "Responsive Blazor WebAssembly and Server applications, reusable component libraries, deterministic state management, and end-to-end API integration.",
            IdealFor: "Organizations building internal operational tools, data-intensive dashboards, collaborative platforms, or early-stage SaaS products.",
            Pricing: "Custom quote · Fixed-scope or milestone"
        ),
        new(
            Title: "Performance Audits & Technical Refactoring",
            Deliverables: "Latency and throughput profiling, query and algorithmic optimization, architectural simplification, and actionable remediation documentation.",
            IdealFor: "Teams maintaining existing .NET or web codebases facing degraded performance, high defect rates, or rising maintenance overhead.",
            Pricing: "Fixed-scope engagement"
        )
    ];

    public IReadOnlyList<ReviewItem> GetReviews() => [
        new(
            AuthorName: "Akhil Khatri",
            Role: "Research & Development Partner",
            Company: null,
            Quote: "During our research paper and final-year social media project, we ran into tight bottlenecks trying to keep our system architecture aligned with our paper's findings as features kept shifting. Areeb stepped in to restructure the workflow—isolating the core modules, tightening the technical documentation, and helping us debug the integration issues so everything came together cleanly before submission.",
            ProjectContext: "Research Paper & Final-Year Social Media Project",
            ReferenceUrl: "https://www.linkedin.com/in/akil-khatri/",
            Rating: 5
        ),
        new(
            AuthorName: "Maaz Shaikh",
            Role: "Lecturer in Artificial Intelligence & Data Science Department",
            Company: null,
            Quote: "Areeb was consistently attentive and analytically sharp in my lectures. Rather than settling for surface-level answers, he asked thoughtful questions about how concepts work under the hood and approached coursework and assignments with genuine discipline and clarity.",
            ProjectContext: "Computer Science Coursework",
            ReferenceUrl: "https://www.linkedin.com/in/maaz-shaikh-932374269/",
            Rating: 5
        )
        // new(
        //     AuthorName: "Dr. Ashwini Jha",
        //     Role: "Associate Professor in CSE Dept. & Mentor in Final year project and Research",
        //     Company: null,
        //     Quote: "Areeb consistently stood out for his structured approach to problem-solving and clean implementation. During his final-year project and research paper evaluation, he didn't just present working features—he clearly justified the architectural trade-offs, responded thoughtfully to technical feedback, and maintained strong discipline in both code quality and documentation.",
        //     ProjectContext: "Final year project & Research Paper",
        //     ReferenceUrl: "https://www.linkedin.com/in/ashwinijha/",
        //     Rating: 5
        // )
    ];

}