import { Component, inject, input } from '@angular/core';
import { BlogPostService } from '../../blogpost/services/blog-post-service';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-blog-details',
  imports: [DatePipe],
  templateUrl: './blog-details.html',
  styleUrl: './blog-details.css',
})
export class BlogDetails {
url = input<string | undefined>();
blogPostService = inject(BlogPostService);
blogDetailsRef = this.blogPostService.getBlogPostByUrlHandle(this.url);
isLoading = this.blogDetailsRef.isLoading;
blogDeatilsResponse = this.blogDetailsRef.value;



//Fetch the blog-details using URL
}
