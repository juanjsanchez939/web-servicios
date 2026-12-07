using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StackFive.Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261206000000_CorrectTeamMemberNames")]
public sealed class CorrectTeamMemberNames : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE team_members AS member
            SET slug = correction.slug, name = correction.full_name
            FROM (VALUES
                ('angela-publiese', 'angela-pugliese', 'Ángela Pugliese'),
                ('rodrigo-alamino', 'rodrigo-canadas', 'Rodrigo Cañadas')
            ) AS correction(previous_slug, slug, full_name)
            WHERE member.slug = correction.previous_slug;

            UPDATE blog_posts AS post
            SET author_slug = correction.slug
            FROM (VALUES
                ('angela-publiese', 'angela-pugliese'),
                ('rodrigo-alamino', 'rodrigo-canadas')
            ) AS correction(previous_slug, slug)
            WHERE post.author_slug = correction.previous_slug;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE team_members AS member
            SET slug = correction.slug, name = correction.full_name
            FROM (VALUES
                ('angela-pugliese', 'angela-publiese', 'Angela Publiese'),
                ('rodrigo-canadas', 'rodrigo-alamino', 'Rodrigo Alamino')
            ) AS correction(previous_slug, slug, full_name)
            WHERE member.slug = correction.previous_slug;

            UPDATE blog_posts AS post
            SET author_slug = correction.slug
            FROM (VALUES
                ('angela-pugliese', 'angela-publiese'),
                ('rodrigo-canadas', 'rodrigo-alamino')
            ) AS correction(previous_slug, slug)
            WHERE post.author_slug = correction.previous_slug;
            """);
    }
}
