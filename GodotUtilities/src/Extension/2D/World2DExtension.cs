using Godot;

namespace GodotUtilities;

public readonly record struct RaycastHit2D(Vector2 Position, Vector2 Normal, GodotObject Collider);

public static class World2DExtension
{
    private static PhysicsRayQueryParameters2D RayQuery => field ??= new();
    private static PhysicsShapeQueryParameters2D ShapeQuery => field ??= new();

    private static PhysicsIntersectRayResult2D RayHit => field ??= new();
    private static PhysicsIntersectShapeResult2D ShapeHit => field ??= new();
    private static PhysicsIntersectShapeResult2D SingleShapeHit => field ??= new() { MaxIntersections = 1 };

    extension(World2D world)
    {
        /// <summary>Casts a ray between two points.</summary>
        /// <remarks><paramref name="result"/> is only valid when this returns true. A miss leaves old data in it.</remarks>
        public bool Raycast(Vector2 from, Vector2 to, PhysicsIntersectRayResult2D result, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            var query = RayQuery;
            query.From = from;
            query.To = to;
            query.CollisionMask = mask;
            query.CollideWithBodies = targets.HasFlag(QueryTargets.Bodies);
            query.CollideWithAreas = targets.HasFlag(QueryTargets.Areas);

            return world.DirectSpaceState.IntersectRayInto(query, result);
        }

        /// <summary>Casts a ray and returns a copy of the hit, or default on a miss.</summary>
        public bool Raycast(Vector2 from, Vector2 to, out RaycastHit2D hit, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            if (!world.Raycast(from, to, RayHit, mask, targets))
            {
                hit = default;
                return false;
            }

            hit = new(RayHit.Position, RayHit.Normal, RayHit.Collider);
            return true;
        }

        /// <inheritdoc cref="Raycast(World2D, Vector2, Vector2, out RaycastHit2D, uint, QueryTargets)"/>
        public bool Raycast(Vector2 origin, Vector2 direction, float distance, out RaycastHit2D hit,
            uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.Raycast(origin, origin + direction * distance, out hit, mask, targets);
        }

        /// <inheritdoc cref="Raycast(World2D, Vector2, Vector2, PhysicsIntersectRayResult2D, uint, QueryTargets)"/>
        public bool Raycast(Vector2 origin, Vector2 direction, float distance, PhysicsIntersectRayResult2D result,
            uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.Raycast(origin, origin + direction * distance, result, mask, targets);
        }

        /// <summary>Fills <paramref name="result"/> with the overlaps and returns their count.</summary>
        /// <remarks>The limit is <c>result.MaxIntersections</c>. Loop up to the returned count.</remarks>
        public int OverlapShape(Shape2D shape, Vector2 position, PhysicsIntersectShapeResult2D result, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            var query = ShapeQuery;
            query.Shape = shape;
            query.Transform = new Transform2D(0, position);
            query.CollisionMask = mask;
            query.CollideWithBodies = targets.HasFlag(QueryTargets.Bodies);
            query.CollideWithAreas = targets.HasFlag(QueryTargets.Areas);

            return world.DirectSpaceState.IntersectShapeInto(query, result) ? result.GetIntersectionCount() : 0;
        }

        public GodotObject[] OverlapShape(Shape2D shape, Vector2 position, uint mask = uint.MaxValue, int maxResults = 32, QueryTargets targets = QueryTargets.Bodies)
        {
            var hits = ShapeHit;
            hits.MaxIntersections = maxResults;

            int count = world.OverlapShape(shape, position, hits, mask, targets);
            if (count == 0)
                return [];

            var colliders = new GodotObject[count];
            for (int i = 0; i < count; i++)
                colliders[i] = hits.GetCollider(i);

            return colliders;
        }

        public bool CheckShape(Shape2D shape, Vector2 position, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.OverlapShape(shape, position, SingleShapeHit, mask, targets) > 0;
        }

        public bool CheckShape(Shape2D shape, Vector2 position, out GodotObject collider, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            var hit = world.CheckShape(shape, position, mask, targets);
            collider = hit ? SingleShapeHit.GetCollider(0) : null;
            return hit;
        }
    }
}
