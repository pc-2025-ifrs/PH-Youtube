﻿﻿using Youtube.Model;
using Youtube.Repository;
using Youtube.Controller;

Console.WriteLine("=== YouTube System ===");

var accountRepository = new AccountRepository();
var videoRepository = new VideoRepository();
var commentRepository = new CommentRepository();

var accountController = new AccountController(accountRepository);
var videoController = new VideoController(videoRepository, accountRepository);
var commentController = new CommentController(commentRepository);

Console.WriteLine("\n1. Criando contas...");
var marcioAccount = accountController.CreateAccount("MarcioTorres", "Canal oficial do Marcio Torres");
var anaAccount = accountController.CreateAccount("AnaSilva", "Canal de tecnologia e programação");

Console.WriteLine($"Conta criada: {marcioAccount.Name} - ID: {marcioAccount.Id}");
Console.WriteLine($"Conta criada: {anaAccount.Name} - ID: {anaAccount.Id}");

Console.WriteLine("\n2. Criando vídeos...");
var video1 = videoController.CreateVideo("Aprendendo C#", marcioAccount.Id);
var video2 = videoController.CreateVideo("ASP.NET Core Tutorial", anaAccount.Id);

Console.WriteLine($"Vídeo criado: {video1.Title} - ID: {video1.Id}");
Console.WriteLine($"Vídeo criado: {video2.Title} - ID: {video2.Id}");

Console.WriteLine("\n3. Interagindo com vídeos...");
videoController.AddView(video1.Id);
videoController.AddLike(video1.Id);
videoController.AddLike(video1.Id);
videoController.AddComment(video1.Id, anaAccount.Name, "Ótimo tutorial!");

videoController.AddView(video2.Id);
videoController.AddLike(video2.Id);
videoController.AddDislike(video2.Id);
videoController.AddComment(video2.Id, marcioAccount.Name, "Muito bom conteúdo!");

Console.WriteLine("\n4. Adicionando subscribers...");
accountController.AddSubscriber(marcioAccount.Id);
accountController.AddSubscriber(marcioAccount.Id);
accountController.AddSubscriber(anaAccount.Id);

Console.WriteLine("\n5. Listando todas as contas:");
var allAccounts = accountController.GetAllAccounts();
foreach (var account in allAccounts)
{
    Console.WriteLine($"- {account.Name}: {account.Subscribers} subscribers, {account.Inscricoes} inscrições");
}

Console.WriteLine("\n6. Listando todos os vídeos:");
var allVideos = videoController.GetAllVideos();
foreach (var video in allVideos)
{
    Console.WriteLine($"- {video.Title} (Owner: {video.Owner}): {video.Views} views, {video.Like} likes, {video.Dislike} dislikes");
    Console.WriteLine($"  Comentários: {video.Comments.Count}");
    foreach (var comment in video.Comments)
    {
        Console.WriteLine($"    - {comment.Writter}: {comment.Text}");
    }
}

Console.WriteLine($"\n7. Vídeos do {marcioAccount.Name}:");
var marcioVideos = videoController.GetVideosByOwner(marcioAccount.Id);
foreach (var video in marcioVideos)
{
    Console.WriteLine($"- {video.Title}");
}

Console.WriteLine("\n=== Sistema finalizado ===");