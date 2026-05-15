using System;
using System.Collections.Generic;

delegate void NotificationHandler(Notification n);

enum NotificationType { Info, Warning, Error }

class Notification
{
    public string Id { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public int Priority { get; set; }
    public DateTime DateTime { get; set; }
    public string[] Tags { get; set; }
}

class NotificationEventArgs : EventArgs
{
    public Notification Notification { get; set; }

    public NotificationEventArgs(Notification n)
    {
        Notification = n;
    }
}

class NotificationCenter
{
    public event EventHandler<NotificationEventArgs> NotificationSent;
    public event EventHandler<NotificationEventArgs> NotificationRead;
    public event EventHandler<NotificationEventArgs> NotificationExpired;
    public event EventHandler<int> UnreadCountChanged;
    public event EventHandler CenterFull;
    private List<Notification> unread = new List<Notification>();


    public void Send(Notification n)
    {
        unread.Add(n);
        NotificationSent?.Invoke(this, new NotificationEventArgs(n));
        UnreadCountChanged?.Invoke(this, unread.Count);
        if (unread.Count > 100)
        {
            CenterFull?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Read(Notification n)
    {
        unread.Remove(n);
        NotificationRead?.Invoke(this, new NotificationEventArgs(n));
        UnreadCountChanged?.Invoke(this, unread.Count);
    }

    public void Expire(Notification n)
    {
        unread.Remove(n);
        NotificationExpired?.Invoke(this, new NotificationEventArgs(n));
    }
}

class EmailChannel
{
    public void Subscribe(NotificationCenter center)
    {
        center.NotificationSent += OnNotification;
    }

    public void Unsubscribe(NotificationCenter center)
    {
        center.NotificationSent -= OnNotification;
    }

    private void OnNotification(object sender, NotificationEventArgs e)
    {
        if (e.Notification.Priority >= 3)
        {
            Console.WriteLine($"[EMAIL] {e.Notification.Title}");
        }
    }
}

class PushChannel
{
    public void Subscribe(NotificationCenter center)
    {
        center.NotificationSent += OnNotification;
    }

    public void Unsubscribe(NotificationCenter center)
    {
        center.NotificationSent -= OnNotification;
    }

    private void OnNotification(object sender, NotificationEventArgs e)
    {
        Console.WriteLine($"[PUSH] {e.Notification.Title}");
    }
}

class QuietHoursFilter
{
    private NotificationCenter center;
    private EventHandler<NotificationEventArgs> handler;

    public QuietHoursFilter(NotificationCenter c)
    {
        center = c;
        handler = BlockAtNight;
    }

    public void Enable()
    {
        center.NotificationSent += handler;
    }

    public void Disable()
    {
        center.NotificationSent -= handler;
    }

    private void BlockAtNight(object sender, NotificationEventArgs e)
    {
        int hour = DateTime.Now.Hour;
        if (hour >= 22 || hour < 8)
        {
            Console.WriteLine($"[QUIET HOURS BLOCKED] {e.Notification.Title}");
        }
    }
}

class NotificationRouter
{
    private List<
        (
            Predicate<Notification> condition,
            Action<Notification> handler
        )>
        routes = new List<
            (
                Predicate<Notification>,
                Action<Notification>
            )
        >();

    public void AddRoute(Predicate<Notification> when, Action<Notification> then)
    {
        routes.Add((when, then));
    }

    public void Route(Notification n)
    {
        foreach (var route in routes)
        {
            if (route.condition(n))
            {
                route.handler(n);
                return;
            }
        }
    }

    public static NotificationRouter Default()
    {
        NotificationRouter router = new NotificationRouter();

        router.AddRoute(n => n.Priority == 5, n =>
            {
                Console.WriteLine($"[ALL CHANNELS] {n.Title}");
            }
        );

        router.AddRoute(n => n.Priority >= 3 && n.Priority <= 4, n =>
            {
                Console.WriteLine($"[EMAIL + PUSH] {n.Title}");
            }
        );

        router.AddRoute(n => n.Priority <= 2, n =>
            {
                Console.WriteLine($"[PUSH ONLY] {n.Title}");
            }
        );

        return router;
    }
}

class NotificationAggregator
{
    private List<NotificationCenter> centers = new List<NotificationCenter>();

    private List<Notification> allNotifications = new List<Notification>();

    private HashSet<string> unreadIds = new HashSet<string>();

    public void Subscribe(NotificationCenter nc)
    {
        centers.Add(nc);

        nc.NotificationSent += OnSent;
        nc.NotificationRead += OnRead;
    }

    public void Unsubscribe(NotificationCenter nc)
    {
        centers.Remove(nc);

        nc.NotificationSent -= OnSent;
        nc.NotificationRead -= OnRead;
    }

    private void OnSent(object sender,NotificationEventArgs e)
    {
        allNotifications.Add(e.Notification);

        unreadIds.Add(e.Notification.Id);
    }

    private void OnRead(object sender, NotificationEventArgs e)
    {
        unreadIds.Remove(e.Notification.Id);
    }

    public IEnumerable<Notification> GetAll(Predicate<Notification> filter)
    {
        foreach (Notification n in allNotifications)
        {
            if (filter(n))
            {
                yield return n;
            }
        }
    }

    public IEnumerable<Notification> GetByTag(string tag)
    {
        foreach (Notification n in allNotifications)
        {
            if (n.Tags != null)
            {
                foreach (string t in n.Tags)
                {
                    if (t == tag)
                    {
                        yield return n;
                    }
                }
            }
        }
    }

    public Dictionary<NotificationType,(int total, int unread)> GetStats()
    {
        Dictionary< NotificationType,(int total, int unread)> stats =
            new Dictionary<
                NotificationType,
                (int total, int unread)
            >();

        foreach (NotificationType type in Enum.GetValues(typeof(NotificationType)))
        {
            stats[type] = (0, 0);
        }

        foreach (Notification n in allNotifications)
        {
            var current =
                stats[n.Type];

            current.total++;

            if (unreadIds.Contains(n.Id))
            {
                current.unread++;
            }

            stats[n.Type] = current;
        }

        return stats;
    }

    public void PrintInbox(int last = 20)
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("ID\tТип\tПріорітет\tЧас\tСтатистика");

        int start = Math.Max(0,allNotifications.Count - last);

        for (int i = start;i < allNotifications.Count;i++)
        {
            Notification n = allNotifications[i];

            string status =  unreadIds.Contains(n.Id)? "Unread": "Read";

            Console.WriteLine(
                $"{n.Id}\t" +
                $"{n.Type}\t" +
                $"{n.Priority}\t\t" +
                $"{n.DateTime:HH:mm:ss}\t" +
                $"{status}"
            );
        }
    }
}

class Program
{
    static void Main()
    {
        Func<Notification, bool> highPriority =n => n.Priority >= 3;
        Func<Notification, bool> isError =n => n.Type == NotificationType.Error;
        Func<Notification, string> toJson =n => $"{{ Id: {n.Id}, Title: {n.Title} }}";
        Func<Notification, string> toCsv =n => $"{n.Id},{n.Title},{n.Priority}";
        Func<Notification, string> toHuman = n =>$"[{n.Type}] {n.Title}";

        Action<string> console =s => Console.WriteLine($"[Console] {s}");
        Action<string> file = s => Console.WriteLine( $"[File] {s}");
        Action<string> network = s => Console.WriteLine($"[HTTP POST] {s}");
        Action<string> allChannels = console + file + network;

        Func<NotificationType, NotificationHandler > MakeTypeHandler =t =>n =>
            {
                if (n.Type == t)
                {
                    Console.WriteLine($"[TYPE HANDLER] {n.Title}");
                }
            };

        Func<int,Func<Notification, bool>> MakePriorityFilter =minPriority => n =>n.Priority >= minPriority;

        HashSet<string> seen = new HashSet<string>();

        Func<Notification, bool> deduplicate = n =>
            {
                if (seen.Contains(n.Id))
                {
                    return false;
                }

                seen.Add(n.Id);

                return true;
            };

        Func<int, Action<Notification>>MakeRateLimiter = maxPerMinute =>
                {
                    Queue<DateTime> queue = new Queue<DateTime>();
                    return n =>
                    {
                        DateTime now = DateTime.Now;

                        while (queue.Count > 0 &&(now - queue.Peek()).TotalMinutes >= 1)
                        {
                            queue.Dequeue();
                        }

                        if (
                            queue.Count < maxPerMinute
                        )
                        {
                            queue.Enqueue(now);

                            Console.WriteLine($"[RATE OK] {n.Title}");
                        }
                        else
                        {
                            Console.WriteLine($"[RATE LIMITED] {n.Title}");
                        }
                    };
                };

        NotificationCenter center = new NotificationCenter();

        NotificationAggregator aggregator = new NotificationAggregator();

        aggregator.Subscribe(center);

        center.UnreadCountChanged += (sender, count) =>
            {
                Console.WriteLine($"[BADGE] Unread: {count}");
            };

        center.CenterFull +=
            (sender, e) =>
            {
                Console.WriteLine("[CENTER FULL]");
            };

        EmailChannel email = new EmailChannel();

        PushChannel push =new PushChannel();

        QuietHoursFilter quiet = new QuietHoursFilter(center);

        email.Subscribe(center);
        push.Subscribe(center);
        quiet.Enable();

        Notification n1 = new Notification
            {
                Id = "1",
                Type = NotificationType.Error,
                Title = "Server Down",
                Body = "Critical error",
                Priority = 5,
                DateTime = DateTime.Now,
                Tags =
                    new string[]
                    {
                        "server",
                        "critical"
                    }
            };

        Notification n2 = new Notification
            {
                Id = "2",
                Type = NotificationType.Warning,
                Title = "CPU Warning",
                Body = "CPU usage high",
                Priority = 4,
                DateTime = DateTime.Now,
                Tags =
                    new string[]
                    {
                        "cpu",
                        "warning"
                    }
            };

        Notification n3 = new Notification
            {
                Id = "3",
                Type = NotificationType.Info,
                Title = "Update",
                Body = "New update",
                Priority = 2,
                DateTime = DateTime.Now,
                Tags =
                    new string[]
                    {
                        "update"
                    }
            };

        allChannels(toHuman(n1));

        NotificationHandler errorHandler = MakeTypeHandler(NotificationType.Error);

        errorHandler(n1);

        var priorityFilter = MakePriorityFilter(3);

        Console.WriteLine(priorityFilter(n1));
        Console.WriteLine(deduplicate(n1));
        Console.WriteLine(deduplicate(n1));

        var limiter = MakeRateLimiter(2);

        limiter(n1);
        limiter(n1);
        limiter(n1);

        center.Send(n1);
        center.Send(n2);
        center.Send(n3);
        center.Read(n1);

        NotificationRouter router = NotificationRouter.Default();

        router.Route(n1);
        router.Route(n2);
        router.Route(n3);
        email.Unsubscribe(center);

        
        Console.WriteLine("\nInbox");

        aggregator.PrintInbox();
        Console.WriteLine("\n Статистика");

        var stats =
            aggregator.GetStats();

        foreach (var item in stats)
        {
            Console.WriteLine( $"{item.Key} | " +$"Total: {item.Value.total} | " +$"Unread: {item.Value.unread}");
        }

        Console.WriteLine("\nВідфільтроно");

        foreach ( Notification n in aggregator.GetAll( x => x.Priority >= 3))
        {
            Console.WriteLine(n.Title);
        }
        Console.WriteLine("\nПошук по тегу");

        foreach (Notification n in aggregator.GetByTag("server"))
        {
            Console.WriteLine(n.Title);
        }
    }
}


