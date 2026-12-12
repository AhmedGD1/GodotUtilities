using Godot;

namespace GodotUtilities;

public readonly record struct RaycastHit3D(Vector3 Position, Vector3 Normal, GodotObject Collider);

public static class World3DExtension
{
    private static PhysicsRayQueryParameters3D RayQuery => field ??= new();
    private static PhysicsShapeQueryParameters3D ShapeQuery => field ??= new();

    private static PhysicsIntersectRayResult3D RayHit => field ??= new();
    private static PhysicsIntersectShapeResult3D ShapeHit => field ??= new();
    private static PhysicsIntersectShapeResult3D SingleShapeHit => field ??= new() { MaxIntersections = 1 };

    extension(World3D world)
    {
        /// <summary>Casts a ray between two points.</summary>
        /// <remarks><paramref name="result"/> is only valid when this returns true. A miss leaves old data in it.</remarks>
        public bool Raycast(Vector3 from, Vector3 to, PhysicsIntersectRayResult3D result, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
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
        public bool Raycast(Vector3 from, Vector3 to, out RaycastHit3D hit, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            if (!world.Raycast(from, to, RayHit, mask, targets))
            {
                hit = default;
                return false;
            }

            hit = new(RayHit.Position, RayHit.Normal, RayHit.Collider);
            return true;
        }

        /// <inheritdoc cref="Raycast(World3D, Vector3, Vector3, out RaycastHit3D, uint, QueryTargets)"/>
        public bool Raycast(Vector3 origin, Vector3 direction, float distance, out RaycastHit3D hit,
            uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.Raycast(origin, origin + direction * distance, out hit, mask, targets);
        }

        /// <inheritdoc cref="Raycast(World3D, Vector3, Vector3, PhysicsIntersectRayResult3D, uint, QueryTargets)"/>
        public bool Raycast(Vector3 origin, Vector3 direction, float distance, PhysicsIntersectRayResult3D result,
            uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.Raycast(origin, origin + direction * distance, result, mask, targets);
        }

        /// <summary>Fills <paramref name="result"/> with the overlaps and returns their count.</summary>
        /// <remarks>The limit is <c>result.MaxIntersections</c>. Loop up to the returned count.</remarks>
        public int OverlapShape(Shape3D shape, Vector3 position, PhysicsIntersectShapeResult3D result, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            var query = ShapeQuery;
            query.Shape = shape;
            query.Transform = new Transform3D(Basis.Identity, position);
            query.CollisionMask = mask;
            query.CollideWithBodies = targets.HasFlag(QueryTargets.Bodies);
            query.CollideWithAreas = targets.HasFlag(QueryTargets.Areas);

            return world.DirectSpaceState.IntersectShapeInto(query, result) ? result.GetIntersectionCount() : 0;
        }

        public GodotObject[] OverlapShape(Shape3D shape, Vector3 position, uint mask = uint.MaxValue, int maxResults = 32, QueryTargets targets = QueryTargets.Bodies)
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

        public bool CheckShape(Shape3D shape, Vector3 position, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            return world.OverlapShape(shape, position, SingleShapeHit, mask, targets) > 0;
        }

        public bool CheckShape(Shape3D shape, Vector3 position, out GodotObject collider, uint mask = uint.MaxValue, QueryTargets targets = QueryTargets.Bodies)
        {
            var hit = world.CheckShape(shape, position, mask, targets);
            collider = hit ? SingleShapeHit.GetCollider(0) : null;
            return hit;
        }
    }
}
