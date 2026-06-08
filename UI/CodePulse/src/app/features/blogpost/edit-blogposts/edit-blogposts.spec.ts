import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditBlogposts } from './edit-blogposts';

describe('EditBlogposts', () => {
  let component: EditBlogposts;
  let fixture: ComponentFixture<EditBlogposts>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditBlogposts]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EditBlogposts);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
