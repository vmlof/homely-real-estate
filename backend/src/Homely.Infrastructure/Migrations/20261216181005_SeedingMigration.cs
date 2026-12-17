using Homely.Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Homely.Infrastructure.Migrations
{
    public partial class SeedingMigration : Migration
    {
        private const int FirstId = 1;
        private const int Managers = 10;
        private const int Tenants = 15;
        private const int PropertiesPerManager = 5;
        private const int LeasesPerProperty = 5;
        private const int Properties = Managers * PropertiesPerManager;
        private const int HistoricalLeases = Properties * LeasesPerProperty;
        private const int Applications = HistoricalLeases + Managers;
        
        protected override void Up(MigrationBuilder mb)
        {
            var passwordHash = new PasswordHasher().Hash("change123");
        mb.Sql($"""
            CREATE TEMP TABLE homely_seed_accounts (slot integer PRIMARY KEY, name text, email text) ON COMMIT DROP;
            INSERT INTO homely_seed_accounts (slot, name, email) VALUES
                (0, 'John Smith', 'john.smith@example.com'),
                (1, 'Sarah Johnson', 'sarah.johnson@example.com'),
                (2, 'Michael Brown', 'michael.brown@example.com'),
                (3, 'Emily Davis', 'emily.davis@example.com'),
                (4, 'Robert Wilson', 'robert.wilson@example.com'),
                (5, 'Lisa Thompson', 'lisa.thompson@example.com'),
                (6, 'Daniel Martinez', 'daniel.martinez@example.com'),
                (7, 'Olivia Garcia', 'olivia.garcia@example.com'),
                (8, 'Ethan Rodriguez', 'ethan.rodriguez@example.com'),
                (9, 'Sophia Kim', 'sophia.kim@example.com'),
                (10, 'Carol White', 'carol.white@example.com'),
                (11, 'Bob Green', 'bob.green@example.com'),
                (12, 'Alice Brown', 'alice.brown@example.com'),
                (13, 'David Lee', 'david.lee@example.com'),
                (14, 'Emma Taylor', 'emma.taylor@example.com'),
                (15, 'Frank Wilson', 'frank.wilson@example.com'),
                (16, 'Grace Miller', 'grace.miller@example.com'),
                (17, 'Henry Wilson', 'henry.wilson@example.com'),
                (18, 'Isabella Garcia', 'isabella.garcia@example.com'),
                (19, 'Jack Thompson', 'jack.thompson@example.com'),
                (20, 'Karen Martinez', 'karen.martinez@example.com'),
                (21, 'Liam Johnson', 'liam.johnson@example.com'),
                (22, 'Mia Rodriguez', 'mia.rodriguez@example.com'),
                (23, 'Noah Kim', 'noah.kim@example.com'),
                (24, 'Olivia Chen', 'olivia.chen@example.com');

            INSERT INTO users (id, email, password_hash, role)
            SELECT {FirstId} + slot, email, '{passwordHash}', CASE WHEN slot < {Managers} THEN 0 ELSE 1 END
            FROM homely_seed_accounts;

            INSERT INTO managers (id, user_id, name, phone_number)
            SELECT {FirstId} + slot, {FirstId} + slot, name,
                   '+120255501' || lpad(slot::text, 2, '0')
            FROM homely_seed_accounts WHERE slot < {Managers};

            INSERT INTO tenants (id, user_id, name, phone_number)
            SELECT {FirstId} + slot - {Managers}, {FirstId} + slot, name,
                   '+120255501' || lpad(slot::text, 2, '0')
            FROM homely_seed_accounts WHERE slot >= {Managers};

            CREATE TEMP TABLE homely_seed_catalog ON COMMIT DROP AS
            SELECT {FirstId} + location.slot * {PropertiesPerManager} + unit.slot AS id,
                   {FirstId} + location.slot AS manager_id,
                   location.name, location.city, location.state, location.zip,
                   location.lat + unit.slot * 0.004 AS latitude,
                   location.lon - unit.slot * 0.004 AS longitude,
                   unit.slot AS variant,
                   1000 + location.slot * 120 + unit.slot * 220 AS rent
            FROM (VALUES
                (0, 'Sunny Downtown Apartment', 'Pasadena', 'CA', '91101', 34.1478, -118.1445),
                (1, 'Cozy Beach House', 'Santa Monica', 'CA', '90401', 34.0195, -118.4912),
                (2, 'Modern City Loft', 'Los Angeles', 'CA', '90012', 34.0522, -118.2437),
                (3, 'Spacious Family Home', 'Long Beach', 'CA', '90802', 33.7667, -118.1926),
                (4, 'Luxury Penthouse', 'New York', 'NY', '10001', 40.7128, -74.0059),
                (5, 'Cozy Studio Apartment', 'Malibu', 'CA', '90265', 34.0259, -118.7745),
                (6, 'Historic Brownstone', 'Glendale', 'CA', '91203', 34.1425, -118.2547),
                (7, 'Urban Micro-Apartment', 'Torrance', 'CA', '90503', 33.8358, -118.3526),
                (8, 'Mountain View Cabin', 'Miami', 'FL', '33139', 25.7826, -80.1300),
                (9, 'Eco-Friendly Tiny House', 'Beverly Hills', 'CA', '90210', 34.0736, -118.4004)
            ) AS location(slot, name, city, state, zip, lat, lon)
            CROSS JOIN generate_series(0, {PropertiesPerManager - 1}) AS unit(slot);

            INSERT INTO locations (id, address, city, state, country, postal_code, latitude, longitude)
            SELECT id, format('%s Garden Avenue', 101 + variant * 14), city, state, 'United States', zip, latitude, longitude
            FROM homely_seed_catalog;

            INSERT INTO properties (id, name, description, price_per_month, security_deposit, application_fee,
                is_pets_allowed, is_parking_included, beds, baths, square_feet, property_type, posted_date,
                number_of_reviews, average_rating, location_id, manager_id, amenities, highlights, photo_ids)
            SELECT id,
                   CASE WHEN variant = 0 THEN name ELSE format('%s %s', city,
                        (ARRAY['Apartment', 'Garden Cottage', 'Townhouse', 'Courtyard Villa', 'Tiny House'])[variant + 1]) END,
                   format('Residential rental in %s near local shops and parks.', city),
                   rent, rent, 50, (id + variant) % 3 <> 0, variant % 2 = 0,
                   (ARRAY[2, 2, 3, 4, 1])[variant + 1], 1 + variant % 2, 650 + variant * 260,
                   (ARRAY[3, 6, 5, 4, 2])[variant + 1], TIMESTAMPTZ '2018-09-01 12:00:00+00',
                   0, NULL, id, manager_id,
                   CASE WHEN variant % 2 = 0 THEN ARRAY['air_conditioning','parking']::amenity[]
                        ELSE ARRAY['washer_dryer']::amenity[] END,
                   CASE WHEN variant % 2 = 0 THEN ARRAY['close_to_transit']::highlight[]
                        ELSE ARRAY['quiet_neighborhood']::highlight[] END,
                   ARRAY[]::uuid[]
            FROM homely_seed_catalog;

            INSERT INTO leases (id, start_date, end_date, rent, deposit, property_id, tenant_id)
            SELECT {FirstId} + (catalog.id - {FirstId}) * {LeasesPerProperty} + term.slot,
                   make_date(2019 + term.slot, 2, 1), make_date(2020 + term.slot, 1, 31),
                   catalog.rent, catalog.rent, catalog.id,
                   {FirstId} + ((catalog.id - {FirstId}) + term.slot) % {Tenants}
            FROM homely_seed_catalog AS catalog
            CROSS JOIN generate_series(0, {LeasesPerProperty - 1}) AS term(slot);

            INSERT INTO applications (id, application_date, approved_at, denied_at, preferred_move_in_date,
                status, property_id, tenant_id, name, email, phone_number, message, lease_id)
            SELECT lease.id, (lease.start_date - 21)::timestamp AT TIME ZONE 'UTC',
                   (lease.start_date - 10)::timestamp AT TIME ZONE 'UTC', NULL, lease.start_date,
                   2, lease.property_id, tenant.id, tenant.name, account.email, tenant.phone_number,
                   'I am interested in renting this property.', lease.id
            FROM leases AS lease
            JOIN tenants AS tenant ON tenant.id = lease.tenant_id
            JOIN users AS account ON account.id = tenant.user_id
            WHERE lease.id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1};

            INSERT INTO applications (id, application_date, approved_at, denied_at, status,
                property_id, tenant_id, name, email, phone_number, message)
            SELECT {FirstId + HistoricalLeases} + catalog.manager_id - {FirstId},
                   TIMESTAMPTZ '2018-10-01 12:00:00+00', NULL, TIMESTAMPTZ '2018-10-05 12:00:00+00', 1,
                   catalog.id, tenant.id, tenant.name, account.email, tenant.phone_number,
                   'I would like to apply for this rental.'
            FROM homely_seed_catalog AS catalog
            JOIN tenants AS tenant ON tenant.id = {FirstId} + (catalog.id - {FirstId} + 8) % {Tenants}
            JOIN users AS account ON account.id = tenant.user_id
            WHERE catalog.variant = 0;

            INSERT INTO reviews (id, title, message, rating, created_at, tenant_id, property_id)
            SELECT id, (ARRAY['A solid rental', 'A comfortable stay', 'Would rent again'])[score - 2],
                   (ARRAY['The home matched the listing and the neighborhood was convenient.',
                          'The space was comfortable and the location made daily errands easy.',
                          'The home was well maintained and the rental experience was positive.'])[score - 2],
                   score, (end_date + 7)::timestamp AT TIME ZONE 'UTC', tenant_id, property_id
            FROM (
                SELECT lease.*, 3 + (id - {FirstId}) % 3 AS score
                FROM leases AS lease
                WHERE id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1}
            ) AS rated_leases;

            UPDATE properties AS property
            SET number_of_reviews = summary.total, average_rating = summary.average
            FROM (
                SELECT property_id, count(*)::integer AS total, avg(rating)::real AS average
                FROM reviews GROUP BY property_id
            ) AS summary
            WHERE property.id = summary.property_id AND property.id BETWEEN {FirstId} AND {FirstId + Properties - 1};

            INSERT INTO favorite_properties (tenant_id, property_id)
            SELECT {FirstId} + tenant.slot, {FirstId} + (tenant.slot * 3 + favorite.slot) % {Properties}
            FROM generate_series(0, {Tenants - 1}) AS tenant(slot)
            CROSS JOIN LATERAL generate_series(0, tenant.slot % 5) AS favorite(slot);
            """);

        ValidateSeed(mb);
        }
        
        private static void ValidateSeed(MigrationBuilder mb)
    {
        mb.Sql($"""
            DO $seed$
            DECLARE
                today_utc date := (CURRENT_TIMESTAMP AT TIME ZONE 'UTC')::date;
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM tenants AS t LEFT JOIN favorite_properties AS f ON f.tenant_id = t.id
                    WHERE t.id BETWEEN {FirstId} AND {FirstId + Tenants - 1}
                    GROUP BY t.id HAVING count(f.property_id) NOT BETWEEN 1 AND 5
                ) THEN RAISE EXCEPTION 'Seed tenant favorite count must be between 1 and 5'; END IF;

                IF EXISTS (
                    SELECT 1 FROM managers AS m
                    LEFT JOIN properties AS p ON p.manager_id = m.id
                    LEFT JOIN applications AS a ON a.property_id = p.id
                    WHERE m.id BETWEEN {FirstId} AND {FirstId + Managers - 1}
                    GROUP BY m.id HAVING count(DISTINCT p.id) < 5 OR count(a.id) < 5
                ) THEN RAISE EXCEPTION 'Seed manager requires at least five properties and five applications'; END IF;

                IF EXISTS (
                    SELECT 1 FROM leases
                    WHERE id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1}
                      AND (start_date >= end_date OR end_date >= today_utc)
                ) THEN RAISE EXCEPTION 'Seed leases must have ended'; END IF;

                IF EXISTS (
                    SELECT 1 FROM applications AS a
                    LEFT JOIN leases AS l ON a.lease_id = l.id
                    JOIN properties AS p ON a.property_id = p.id
                    WHERE a.id BETWEEN {FirstId} AND {FirstId + Applications - 1} AND (
                        (a.application_date AT TIME ZONE 'UTC')::date >= today_utc
                        OR a.application_date < p.posted_date
                        OR (a.preferred_move_in_date IS NOT NULL AND
                            (a.preferred_move_in_date < (a.application_date AT TIME ZONE 'UTC')::date OR
                             a.preferred_move_in_date >= today_utc))
                        OR CASE a.status
                            WHEN 2 THEN a.approved_at IS NULL OR a.denied_at IS NOT NULL OR l.id IS NULL
                                OR a.approved_at <= a.application_date
                                OR (a.approved_at AT TIME ZONE 'UTC')::date > l.start_date
                                OR l.end_date >= today_utc OR l.tenant_id <> a.tenant_id OR l.property_id <> a.property_id
                            WHEN 1 THEN a.denied_at IS NULL OR a.approved_at IS NOT NULL OR a.lease_id IS NOT NULL
                                OR a.denied_at <= a.application_date OR (a.denied_at AT TIME ZONE 'UTC')::date >= today_utc
                            ELSE true
                        END
                    )
                ) THEN RAISE EXCEPTION 'Seed application lifecycle is invalid'; END IF;

                IF EXISTS (
                    SELECT 1 FROM properties AS p LEFT JOIN reviews AS r ON r.property_id = p.id
                    WHERE p.id BETWEEN {FirstId} AND {FirstId + Properties - 1}
                    GROUP BY p.id, p.number_of_reviews, p.average_rating
                    HAVING count(r.id) < 5 OR count(DISTINCT r.rating) < 2
                        OR p.number_of_reviews IS DISTINCT FROM count(r.id)::integer
                        OR p.average_rating IS DISTINCT FROM avg(r.rating)::real
                ) OR EXISTS (
                    SELECT 1 FROM reviews AS r
                    WHERE r.id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1}
                      AND (r.rating NOT BETWEEN 3 AND 5 OR (r.created_at AT TIME ZONE 'UTC')::date >= today_utc
                        OR NOT EXISTS (SELECT 1 FROM leases AS l WHERE l.tenant_id = r.tenant_id
                            AND l.property_id = r.property_id AND l.start_date <= (r.created_at AT TIME ZONE 'UTC')::date))
                ) THEN RAISE EXCEPTION 'Seed reviews require eligible tenants, varied ratings and matching summaries'; END IF;

                IF EXISTS (SELECT 1 FROM alerts WHERE tenant_id BETWEEN {FirstId} AND {FirstId + Tenants - 1})
                THEN RAISE EXCEPTION 'Seed must not include alerts'; END IF;
            END
            $seed$;

            DO $sequences$
            DECLARE
                target_table text;
                identity_sequence regclass;
                current_value bigint;
                largest_id bigint;
            BEGIN
                FOREACH target_table IN ARRAY ARRAY['users','managers','tenants','locations','properties','leases','applications','reviews']
                LOOP
                    identity_sequence := pg_get_serial_sequence(target_table, 'id')::regclass;
                    EXECUTE format('SELECT last_value FROM %s', identity_sequence) INTO current_value;
                    EXECUTE format('SELECT max(id) FROM %I', target_table) INTO largest_id;
                    PERFORM setval(identity_sequence, greatest(current_value, largest_id), true);
                END LOOP;
            END
            $sequences$;
            """);
    }

        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql($"""
            LOCK TABLE users, managers, tenants, locations, properties, leases, applications,
                reviews, favorite_properties, alerts, refresh_sessions IN SHARE ROW EXCLUSIVE MODE;

            DO $seed$
            BEGIN
                IF EXISTS (SELECT 1 FROM alerts WHERE tenant_id BETWEEN {FirstId} AND {FirstId + Tenants - 1})
                    OR EXISTS (SELECT 1 FROM refresh_sessions WHERE "UserId" BETWEEN {FirstId} AND {FirstId + Managers + Tenants - 1})
                    OR EXISTS (SELECT 1 FROM reviews WHERE id NOT BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1}
                        AND (property_id BETWEEN {FirstId} AND {FirstId + Properties - 1}
                             OR tenant_id BETWEEN {FirstId} AND {FirstId + Tenants - 1}))
                    OR EXISTS (SELECT 1 FROM applications WHERE id NOT BETWEEN {FirstId} AND {FirstId + Applications - 1}
                        AND (property_id BETWEEN {FirstId} AND {FirstId + Properties - 1}
                             OR tenant_id BETWEEN {FirstId} AND {FirstId + Tenants - 1}
                             OR lease_id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1}))
                    OR EXISTS (
                        SELECT 1 FROM favorite_properties AS f
                        WHERE (f.tenant_id BETWEEN {FirstId} AND {FirstId + Tenants - 1}
                             OR f.property_id BETWEEN {FirstId} AND {FirstId + Properties - 1})
                        AND NOT EXISTS (
                            SELECT 1 FROM generate_series(0, {Tenants - 1}) AS tenant(slot)
                            CROSS JOIN LATERAL generate_series(0, tenant.slot % 5) AS favorite(slot)
                            WHERE f.tenant_id = {FirstId} + tenant.slot
                              AND f.property_id = {FirstId} + (tenant.slot * 3 + favorite.slot) % {Properties}
                        )
                    )
                THEN RAISE EXCEPTION 'Cannot revert the development seed while newer data references it'; END IF;
            END
            $seed$;

            DELETE FROM favorite_properties AS f
            USING generate_series(0, {Tenants - 1}) AS tenant(slot)
            CROSS JOIN LATERAL generate_series(0, tenant.slot % 5) AS favorite(slot)
            WHERE f.tenant_id = {FirstId} + tenant.slot
              AND f.property_id = {FirstId} + (tenant.slot * 3 + favorite.slot) % {Properties};

            DELETE FROM reviews WHERE id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1};
            DELETE FROM applications WHERE id BETWEEN {FirstId} AND {FirstId + Applications - 1};
            DELETE FROM leases WHERE id BETWEEN {FirstId} AND {FirstId + HistoricalLeases - 1};
            DELETE FROM properties WHERE id BETWEEN {FirstId} AND {FirstId + Properties - 1};
            DELETE FROM locations WHERE id BETWEEN {FirstId} AND {FirstId + Properties - 1};
            DELETE FROM tenants WHERE id BETWEEN {FirstId} AND {FirstId + Tenants - 1};
            DELETE FROM managers WHERE id BETWEEN {FirstId} AND {FirstId + Managers - 1};
            DELETE FROM users WHERE id BETWEEN {FirstId} AND {FirstId + Managers + Tenants - 1};
            """);
        }
    }
}
