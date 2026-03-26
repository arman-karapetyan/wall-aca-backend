using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wall_aca_backend.Data;
using wall_aca_backend.Dtos.Posts;
using wall_aca_backend.Entities;
using wall_aca_backend.Filters;
using wall_aca_backend.Models;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private const int MaxPostPageSize = 20;

    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public PostsController(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PostListItemDto>>),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = MaxPostPageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPostPageSize);

        var totalCount = await _dbContext.Posts
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var items = await _dbContext.Posts
            .AsNoTracking()
            .OrderByDescending(p => p.CreateAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PostListItemDto()
            {
                Id = p.Id,
                AuthorId = p.AuthorId,
                AuthorName = p.Author.Username,
                Content = p.Content,
                CreateAt = p.CreateAt,
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count
            })
            .ToListAsync(cancellationToken: cancellationToken);

        var result = new PagedResult<PostListItemDto>()
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            Items = items
        };
        return Ok(ApiResponse<PagedResult<PostListItemDto>>.Ok(result,
            $"Posts retrieved successfully for page {page}, size {pageSize}."));
    }
    
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] int commentPage = 1,
        [FromQuery] int commentPageSize = 20, CancellationToken cancellationToken = default)
    {
        commentPage = Math.Max(1, commentPage);
        commentPageSize = Math.Clamp(commentPageSize, 1, 100);
        var post = await _dbContext.Posts
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PostDto
            {
                Id = p.Id,
                Content = p.Content,
                CreateAt = p.CreateAt,

                AuthorId = p.Author.Id,
                AuthorName = p.Author.Username,
                LikesCount = p.Likes.Count,
                CommentsCount = p.Comments.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (post == null)
        {
            return NotFound(ApiResponse.Fail($"Post: {id} not found."));
        }

        var comments = await _dbContext.Comments
            .AsNoTracking()
            .Where(c => c.PostId == id)
            .OrderByDescending(c => c.CreateAt)
            .Skip((commentPage - 1) * commentPageSize)
            .Take(commentPageSize)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreateAt = c.CreateAt,
                AuthorName = c.Author.Username,
            })
            .ToListAsync(cancellationToken);

        post.Comments = comments;

        return Ok(ApiResponse<PostDto>.Ok(post, "Post retrieved successfully."));
    }

    [HttpPost]
    [TokenAuthorize]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostRequestDto dto,
        CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        var post = new Post()
        {
            AuthorId = userId.Value,
            Content = dto.Content.Trim()
        };

        _dbContext.Posts.Add(post);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = post.Id }, ApiResponse.Ok("Post created successfully."));
    }

    [HttpPost("{postId:guid}/comments")]
    [TokenAuthorize]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateComment(Guid postId, [FromBody] CreateCommentRequestDto dto,
        CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        var postExists = await _dbContext.Posts
            .AsNoTracking()
            .AnyAsync(p => p.Id == postId, cancellationToken);
        if (!postExists)
        {
            return NotFound(ApiResponse.Fail($"Post: {postId} not found."));
        }

        var comment = new Comment
        {
            PostId = postId,
            AuthorId = userId.Value,
            Content = dto.Content.Trim()
        };

        await _dbContext.Comments.AddAsync(comment, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok("Comment created successfully."));
    }

    [HttpDelete("{postId:guid}")]
    [TokenAuthorize]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePost(Guid postId, CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        var post = await _dbContext.Posts.FirstOrDefaultAsync(p => p.Id == postId, cancellationToken);
        if (post == null)
        {
            return NotFound(ApiResponse.Fail($"Post: {postId} not found."));
        }

        var isAllowed = User.IsInRole(nameof(RoleFlags.Admin)) || User.IsInRole(nameof(RoleFlags.Moderator));
        if (post.AuthorId != userId && !isAllowed)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse.Fail($"Only the author or Admin/Moderator can delete this post."));
        }

        _dbContext.Posts.Remove(post);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }


    [HttpDelete("{postId:guid}/comments/{commentId:guid}")]
    [TokenAuthorize]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<PostDto>),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteComment(Guid postId, Guid commentId, CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        var comment =
            await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.PostId == postId,
                cancellationToken);
        if (comment == null)
        {
            return NotFound(ApiResponse.Fail($"Comment: {commentId}, on post: {postId} not found."));
        }

        var isAllowed = User.IsInRole(nameof(RoleFlags.Admin)) || User.IsInRole(nameof(RoleFlags.Moderator));

        if (comment.AuthorId != userId && !isAllowed)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse.Fail($"Only the comment author or Admin/Moderator can delete this comment."));
        }

        _dbContext.Comments.Remove(comment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("{postId:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<PostLikeStatusDto>),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
    [TokenAuthorize]
    public async Task<IActionResult> GetCurrentLikeStatus(Guid postId, CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }

        var exists = await _dbContext.Posts.AnyAsync(p => p.Id == postId, cancellationToken);
        if (!exists)
        {
            return NotFound(ApiResponse.Fail($"Post: {postId} not found."));
        }

        var liked = await _dbContext.PostLikes.AnyAsync(l => l.PostId == postId && l.UserId == userId.Value,
            cancellationToken);
        var dto = new PostLikeStatusDto
        {
            PostId = postId,
            IsLiked = liked
        };

        return Ok(ApiResponse<PostLikeStatusDto>.Ok(dto, "Like status retrieved successfully."));
    }

    [HttpPost("{postId:guid}/like")]
    [TokenAuthorize]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleLike(Guid postId, CancellationToken cancellationToken)
    {
        var userId = User.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.Fail("Invalid user."));
        }
        var exists = await _dbContext.Posts.AnyAsync(p => p.Id == postId, cancellationToken);
        if (!exists)
        {
            return NotFound(ApiResponse.Fail($"Post: {postId} not found."));
        }

        var existingLike =
            await _dbContext.PostLikes.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId,
                cancellationToken);

        if (existingLike!=null)
        {
            _dbContext.PostLikes.Remove(existingLike);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(ApiResponse.Ok("Like removed successfully."));
        }

        var like = new PostLike { PostId = postId, UserId = userId.Value };
        _dbContext.PostLikes.Add(like);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ApiResponse.Ok("Like added successfully."));
    }
}